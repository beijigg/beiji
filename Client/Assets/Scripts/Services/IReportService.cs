public enum ReportDataType : byte
{
    Bomb = 0,
    Heist = 1,
    Picture = 2,
    Energy = 3,
    Club = 4,//redirectID 1:被踢出 2:会长被踢出 3:会长被踢出之后被任命4:被升职 5：被降职
    Aquarium = 5,
}

public class ReportData
{
    public ReportDataType type;
    public int id;
    public string playFabId;
    public string content { get; set; }
}
public interface IReportService
{
    void AddReport(ReportData reportData);
    ReportData GetReportData();
    ReportData GetAquariumReportData();
}
