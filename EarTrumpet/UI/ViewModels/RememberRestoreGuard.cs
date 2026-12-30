using EarTrumpet.DataModel;
using System;
using System.Collections.Concurrent;

namespace EarTrumpet.UI.ViewModels
{
    /// <summary>
    /// Protects a remembered level for a short window after a session appears.
    /// <para>
    /// Windows and media apps frequently write 100% when a session is created or moved to
    /// another endpoint. The remembered value is restored as soon as the session is added,
    /// but that later write would win the race. While a process is inside this window any
    /// volume change we did not make is reverted to the remembered level; after the window
    /// the user is left alone so a normal slider drag never fights the rule.
    /// </para>
    /// <para>
    /// Keyed on the process id, like LaunchVolumeTracker: moving a session to another
    /// device keeps its pid, and a relaunch gets a new one, which starts a fresh window.
    /// </para>
    /// </summary>
    internal static class RememberRestoreGuard
    {
        public static readonly TimeSpan Window = TimeSpan.FromSeconds(3);

        private static readonly ConcurrentDictionary<int, long> s_armedUntilTicks = new ConcurrentDictionary<int, long>();

        public static void Arm(int processId)
        {
            if (processId <= 0)
            {
                return;
            }

            s_armedUntilTicks[processId] = DateTime.UtcNow.Ticks + Window.Ticks;

            // Forget the pid when the process exits. That keeps the dictionary bounded and
            // lets Windows recycle the id safely, exactly like LaunchVolumeTracker.
            ProcessWatcherService.WatchProcess(processId, quitProcessId => s_armedUntilTicks.TryRemove(quitProcessId, out _));
        }

        public static bool IsArmed(int processId)
        {
            if (processId <= 0 || !s_armedUntilTicks.TryGetValue(processId, out var armedUntilTicks))
            {
                return false;
            }

            if (armedUntilTicks <= DateTime.UtcNow.Ticks)
            {
                s_armedUntilTicks.TryRemove(processId, out _);
                return false;
            }

            return true;
        }
    }
}
