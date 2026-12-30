namespace EarTrumpet.UI.Helpers
{
    /// <summary>
    /// Forwards user-driven volume and mute changes to the settings layer so a Remember
    /// volume rule can update the level it restores on the next new session.
    /// <para>
    /// Only gestures the user performed through BetterTrumpet (flyout sliders, mixer,
    /// CLI, undo) reach these hooks. Automatic rule enforcement writes through
    /// SetVolumeWithoutUndo, and app- or OS-initiated WASAPI changes never pass through
    /// the volume setter at all, so a reset to 100% while switching endpoints cannot
    /// overwrite the remembered value.
    /// </para>
    /// </summary>
    internal static class RememberedVolumeCapture
    {
        public static void Record(string exeName, int volumePercent, bool isMuted)
        {
            if (string.IsNullOrWhiteSpace(exeName))
            {
                return;
            }

            App.Settings?.TryCaptureRememberedVolume(exeName, volumePercent, isMuted);
        }
    }
}
