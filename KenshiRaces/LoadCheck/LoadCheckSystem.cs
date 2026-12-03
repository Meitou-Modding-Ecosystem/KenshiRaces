using Meitou.Data;
using Meitou.Data.Save;
using Meitou.Simulation;

namespace KenshiRaces.LoadCheck;

/// <summary>
/// Checks each loaded save for characters whose record or race the data lacks (<see cref="MissingRecords"/>) and warns about them in the log and
/// in <see cref="LoadWarning"/> (docs/kenshi-races.md "Load check"). The save's files are read off the tick thread, once per load; the world is not
/// touched.
/// </summary>
sealed class LoadCheckSystem(GameDatabase data, LoadWarning warning, Action<string> logError) : IWorldReady
{
    public void Ready(World world, bool fromSave)
    {
        if (!fromSave || world.Start.SaveFolder is not { } folder) return;

        Task.Run(() => Check(folder));
    }

    /// <summary>
    /// Reads the save's platoon files and warns when any character's record or race is missing.
    /// </summary>
    void Check(string folder)
    {
        try
        {
            var missing = MissingRecords.Find(SaveFolder.Open(folder), id => data.Find(id) is not null, p => logError($"Load check: {p}"));
            if (missing.Count == 0) return;

            var lines = WarningText.ForSave(missing);
            logError(string.Join(Environment.NewLine, lines));
            warning.Show(lines);
        }
        catch (Exception e)
        {
            logError($"Load check of {folder} failed: {e.Message}");
        }
    }
}
