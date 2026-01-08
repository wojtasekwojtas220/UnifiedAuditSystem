namespace UnifiedAuditSystem
{
    public class XmlToAuditAdapter : IAuditLogger
    {
        // Kompozycja: Adapter zawiera instancję Adaptee
        private readonly LegacyXmlWriter _legacySystem;

        public XmlToAuditAdapter()
        {
            _legacySystem = new LegacyXmlWriter();
            // Adapter może też zarządzać konfiguracją adaptowanego obiektu
            _legacySystem.Connect();
        }

        public void LogInfo(string message)
        {
            // Tłumaczenie danych na format XML
            string xmlPayload = $"<LogEntry><Type>INFO</Type><Body>{message}</Body></LogEntry>";

            // Przekierowanie wywołania (Delegacja)
            _legacySystem.WriteSpecificXmlFormat(xmlPayload, 1);
        }

        public void LogError(string error, int code)
        {
            // Tłumaczenie danych na format XML z kodem błędu
            string xmlPayload = $"<LogEntry><Type>CRITICAL</Type><Code>{code}</Code><Body>{error}</Body></LogEntry>";

            // Przekierowanie wywołania z wysokim priorytetem
            _legacySystem.WriteSpecificXmlFormat(xmlPayload, 99);
        }
    }
}