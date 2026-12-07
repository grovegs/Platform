using GroveGames.Database;

namespace GroveGames.Platform.Unity
{
    public sealed class DatabaseClockStorage : IClockStorage
    {
        public const string DocumentName = "clock";

        private readonly IDocument<ClockSnapshot> _document;

        public DatabaseClockStorage(IDatabase database)
        {
            _document = database.GetDocument<ClockSnapshot>(DocumentName);
        }

        public bool TryLoad(out ClockAnchor anchor)
        {
            var snapshot = _document.Value;

            if (snapshot.UtcNow == default && snapshot.BootId.Length == 0)
            {
                anchor = default;
                return false;
            }

            anchor = new ClockAnchor(snapshot.UtcNow, snapshot.TimeSinceBoot, snapshot.BootId);
            return true;
        }

        public void Save(ClockAnchor anchor)
        {
            var snapshot = _document.Value;
            snapshot.UtcNow = anchor.UtcNow;
            snapshot.TimeSinceBoot = anchor.TimeSinceBoot;
            snapshot.BootId = anchor.BootId;
            _document.Set(snapshot);
        }
    }
}
