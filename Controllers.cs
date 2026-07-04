// ═══════════════════════════════════════════════════════════════
//  Controllers.cs  —  All REST API endpoints
//  Each controller handles GET (list), POST (add),
//  PUT (edit), DELETE operations for one table.
//  Frontend JavaScript calls these via fetch().
// ═══════════════════════════════════════════════════════════════
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.AspNetCore.Mvc;
using CrimeRecordSystem.Models;

namespace CrimeRecordSystem.Controllers
{
    // ─────────────────────────────────────────────────────────
    //  POLICE STATIONS
    // ─────────────────────────────────────────────────────────
    [ApiController, Route("api/stations")]
    public class StationsController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll([FromQuery] string search = "")
        {
            string sql = @"SELECT * FROM PoliceStations
                           WHERE StationName LIKE @s OR City LIKE @s
                              OR District LIKE @s OR Province LIKE @s
                           ORDER BY StationID";
            var dt   = DbHelper.Query(sql, new[]{ new SqlParameter("@s", $"%{search}%") });
            var list = new List<PoliceStation>();
            foreach (DataRow r in dt.Rows)
                list.Add(MapStation(r));
            return Ok(new ApiResponse<List<PoliceStation>>{ Success=true, Data=list, Total=list.Count });
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var dt = DbHelper.Query("SELECT * FROM PoliceStations WHERE StationID=@id",
                                    new[]{ new SqlParameter("@id", id) });
            if (dt.Rows.Count == 0) return NotFound();
            return Ok(new ApiResponse<PoliceStation>{ Success=true, Data=MapStation(dt.Rows[0]) });
        }

        [HttpPost]
        public IActionResult Create([FromBody] PoliceStation m)
        {
            string sql = @"INSERT INTO PoliceStations
                (StationName,City,District,Address,ContactNumber,StationCode,
                 InchargeOfficer,EstablishedDate,Province)
                VALUES(@n,@c,@d,@a,@cn,@sc,@io,@ed,@p)";
            var prms = new[]
            {
                new SqlParameter("@n",  m.StationName),
                new SqlParameter("@c",  m.City),
                new SqlParameter("@d",  m.District),
                new SqlParameter("@a",  m.Address),
                new SqlParameter("@cn", m.ContactNumber),
                new SqlParameter("@sc", m.StationCode),
                new SqlParameter("@io", m.InchargeOfficer),
                new SqlParameter("@ed", m.EstablishedDate),
                new SqlParameter("@p",  m.Province),
            };
            int newId = DbHelper.Insert(sql, prms);
            return Ok(new ApiResponse<int>{ Success=true, Message="Station added", Data=newId });
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] PoliceStation m)
        {
            string sql = @"UPDATE PoliceStations SET
                StationName=@n, City=@c, District=@d, Address=@a,
                ContactNumber=@cn, StationCode=@sc, InchargeOfficer=@io,
                EstablishedDate=@ed, Province=@p
                WHERE StationID=@id";
            var prms = new[]
            {
                new SqlParameter("@n",  m.StationName),
                new SqlParameter("@c",  m.City),
                new SqlParameter("@d",  m.District),
                new SqlParameter("@a",  m.Address),
                new SqlParameter("@cn", m.ContactNumber),
                new SqlParameter("@sc", m.StationCode),
                new SqlParameter("@io", m.InchargeOfficer),
                new SqlParameter("@ed", m.EstablishedDate),
                new SqlParameter("@p",  m.Province),
                new SqlParameter("@id", id),
            };
            DbHelper.Execute(sql, prms);
            return Ok(new ApiResponse<string>{ Success=true, Message="Station updated" });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            DbHelper.Execute("DELETE FROM PoliceStations WHERE StationID=@id",
                             new[]{ new SqlParameter("@id", id) });
            return Ok(new ApiResponse<string>{ Success=true, Message="Station deleted" });
        }

        static PoliceStation MapStation(DataRow r) => new PoliceStation
        {
            StationID       = (int)r["StationID"],
            StationName     = r["StationName"].ToString(),
            City            = r["City"].ToString(),
            District        = r["District"].ToString(),
            Address         = r["Address"].ToString(),
            ContactNumber   = r["ContactNumber"].ToString(),
            StationCode     = r["StationCode"].ToString(),
            InchargeOfficer = r["InchargeOfficer"].ToString(),
            EstablishedDate = Convert.ToDateTime(r["EstablishedDate"]),
            Province        = r["Province"].ToString(),
        };
    }

    // ─────────────────────────────────────────────────────────
    //  CRIME TYPES
    // ─────────────────────────────────────────────────────────
    [ApiController, Route("api/crimetypes")]
    public class CrimeTypesController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll([FromQuery] string search = "")
        {
            var dt   = DbHelper.Query("SELECT * FROM CrimeTypes WHERE CrimeName LIKE @s OR Severity LIKE @s OR PenalCode LIKE @s ORDER BY CrimeTypeID",
                                      new[]{ new SqlParameter("@s", $"%{search}%") });
            var list = new List<CrimeType>();
            foreach (DataRow r in dt.Rows) list.Add(MapCT(r));
            return Ok(new ApiResponse<List<CrimeType>>{ Success=true, Data=list, Total=list.Count });
        }

        [HttpPost]
        public IActionResult Create([FromBody] CrimeType m)
        {
            int id = DbHelper.Insert(
                "INSERT INTO CrimeTypes(CrimeName,Severity,PenalCode,MaxSentenceYrs,IsBailable,Description) VALUES(@n,@s,@p,@m,@b,@d)",
                new[]{ new SqlParameter("@n",m.CrimeName), new SqlParameter("@s",m.Severity),
                       new SqlParameter("@p",m.PenalCode), new SqlParameter("@m",m.MaxSentenceYrs),
                       new SqlParameter("@b",m.IsBailable), new SqlParameter("@d",m.Description) });
            return Ok(new ApiResponse<int>{ Success=true, Message="Crime type added", Data=id });
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] CrimeType m)
        {
            DbHelper.Execute(
                "UPDATE CrimeTypes SET CrimeName=@n,Severity=@s,PenalCode=@p,MaxSentenceYrs=@m,IsBailable=@b,Description=@d WHERE CrimeTypeID=@id",
                new[]{ new SqlParameter("@n",m.CrimeName), new SqlParameter("@s",m.Severity),
                       new SqlParameter("@p",m.PenalCode), new SqlParameter("@m",m.MaxSentenceYrs),
                       new SqlParameter("@b",m.IsBailable), new SqlParameter("@d",m.Description),
                       new SqlParameter("@id",id) });
            return Ok(new ApiResponse<string>{ Success=true, Message="Updated" });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            DbHelper.Execute("DELETE FROM CrimeTypes WHERE CrimeTypeID=@id", new[]{ new SqlParameter("@id",id) });
            return Ok(new ApiResponse<string>{ Success=true, Message="Deleted" });
        }

        static CrimeType MapCT(DataRow r) => new CrimeType
        {
            CrimeTypeID    = (int)r["CrimeTypeID"],
            CrimeName      = r["CrimeName"].ToString(),
            Severity       = r["Severity"].ToString(),
            PenalCode      = r["PenalCode"].ToString(),
            MaxSentenceYrs = (int)r["MaxSentenceYrs"],
            IsBailable     = Convert.ToBoolean(r["IsBailable"]),
            Description    = r["Description"].ToString(),
        };
    }

    // ─────────────────────────────────────────────────────────
    //  OFFICERS
    // ─────────────────────────────────────────────────────────
    [ApiController, Route("api/officers")]
    public class OfficersController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll([FromQuery] string search = "")
        {
            string sql = @"SELECT o.*, ps.StationName FROM Officers o
                           JOIN PoliceStations ps ON o.StationID=ps.StationID
                           WHERE o.FullName LIKE @s OR o.BadgeNumber LIKE @s OR o.Rank LIKE @s OR o.CNIC LIKE @s
                           ORDER BY o.OfficerID";
            var dt = DbHelper.Query(sql, new[]{ new SqlParameter("@s",$"%{search}%") });
            var list = new List<Officer>();
            foreach (DataRow r in dt.Rows) list.Add(MapOfficer(r));
            return Ok(new ApiResponse<List<Officer>>{ Success=true, Data=list, Total=list.Count });
        }

        [HttpPost]
        public IActionResult Create([FromBody] Officer m)
        {
            int id = DbHelper.Insert(
                "INSERT INTO Officers(BadgeNumber,FullName,Rank,CNIC,ContactNumber,StationID,JoiningDate,Gender,Salary,IsActive) VALUES(@b,@fn,@r,@c,@cn,@sid,@jd,@g,@s,1)",
                new[]{ new SqlParameter("@b",m.BadgeNumber), new SqlParameter("@fn",m.FullName),
                       new SqlParameter("@r",m.Rank), new SqlParameter("@c",m.CNIC),
                       new SqlParameter("@cn",m.ContactNumber), new SqlParameter("@sid",m.StationID),
                       new SqlParameter("@jd",m.JoiningDate), new SqlParameter("@g",m.Gender),
                       new SqlParameter("@s",m.Salary) });
            return Ok(new ApiResponse<int>{ Success=true, Message="Officer added", Data=id });
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Officer m)
        {
            DbHelper.Execute(
                "UPDATE Officers SET BadgeNumber=@b,FullName=@fn,Rank=@r,CNIC=@c,ContactNumber=@cn,StationID=@sid,JoiningDate=@jd,Gender=@g,Salary=@s WHERE OfficerID=@id",
                new[]{ new SqlParameter("@b",m.BadgeNumber), new SqlParameter("@fn",m.FullName),
                       new SqlParameter("@r",m.Rank), new SqlParameter("@c",m.CNIC),
                       new SqlParameter("@cn",m.ContactNumber), new SqlParameter("@sid",m.StationID),
                       new SqlParameter("@jd",m.JoiningDate), new SqlParameter("@g",m.Gender),
                       new SqlParameter("@s",m.Salary), new SqlParameter("@id",id) });
            return Ok(new ApiResponse<string>{ Success=true, Message="Updated" });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            DbHelper.Execute("DELETE FROM Officers WHERE OfficerID=@id", new[]{ new SqlParameter("@id",id) });
            return Ok(new ApiResponse<string>{ Success=true, Message="Deleted" });
        }

        static Officer MapOfficer(DataRow r) => new Officer
        {
            OfficerID     = (int)r["OfficerID"],
            BadgeNumber   = r["BadgeNumber"].ToString(),
            FullName      = r["FullName"].ToString(),
            Rank          = r["Rank"].ToString(),
            CNIC          = r["CNIC"].ToString(),
            ContactNumber = r["ContactNumber"].ToString(),
            StationID     = (int)r["StationID"],
            JoiningDate   = Convert.ToDateTime(r["JoiningDate"]),
            Gender        = r["Gender"].ToString(),
            Salary        = Convert.ToDecimal(r["Salary"]),
            IsActive      = Convert.ToBoolean(r["IsActive"]),
            StationName   = r.Table.Columns.Contains("StationName") ? r["StationName"].ToString() : "",
        };
    }

    // ─────────────────────────────────────────────────────────
    //  CRIMINALS
    // ─────────────────────────────────────────────────────────
    [ApiController, Route("api/criminals")]
    public class CriminalsController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll([FromQuery] string search = "", [FromQuery] bool? wanted = null)
        {
            string sql = @"SELECT * FROM Criminals
                           WHERE (FullName LIKE @s OR CNIC LIKE @s OR Address LIKE @s)
                           " + (wanted.HasValue ? "AND IsWanted=@w" : "") + @"
                           ORDER BY CriminalID";
            var prms = new List<SqlParameter>{ new SqlParameter("@s",$"%{search}%") };
            if (wanted.HasValue) prms.Add(new SqlParameter("@w", wanted.Value));
            var dt = DbHelper.Query(sql, prms.ToArray());
            var list = new List<Criminal>();
            foreach (DataRow r in dt.Rows) list.Add(MapCriminal(r));
            return Ok(new ApiResponse<List<Criminal>>{ Success=true, Data=list, Total=list.Count });
        }

        [HttpPost]
        public IActionResult Create([FromBody] Criminal m)
        {
            int id = DbHelper.Insert(
                @"INSERT INTO Criminals(FullName,CNIC,DateOfBirth,Gender,Nationality,Address,ContactNumber,BloodGroup,IsWanted,FingerprintRef)
                  VALUES(@fn,@c,@dob,@g,@n,@a,@cn,@bg,@w,@fp)",
                new[]{ new SqlParameter("@fn",m.FullName), new SqlParameter("@c",m.CNIC),
                       new SqlParameter("@dob",m.DateOfBirth), new SqlParameter("@g",m.Gender),
                       new SqlParameter("@n",m.Nationality), new SqlParameter("@a",m.Address),
                       new SqlParameter("@cn",(object)m.ContactNumber??""),
                       new SqlParameter("@bg",(object)m.BloodGroup??""),
                       new SqlParameter("@w",m.IsWanted),
                       new SqlParameter("@fp",(object)m.FingerprintRef??DBNull.Value) });
            return Ok(new ApiResponse<int>{ Success=true, Message="Criminal record added", Data=id });
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Criminal m)
        {
            DbHelper.Execute(
                "UPDATE Criminals SET FullName=@fn,CNIC=@c,DateOfBirth=@dob,Gender=@g,Nationality=@n,Address=@a,ContactNumber=@cn,BloodGroup=@bg,IsWanted=@w WHERE CriminalID=@id",
                new[]{ new SqlParameter("@fn",m.FullName), new SqlParameter("@c",m.CNIC),
                       new SqlParameter("@dob",m.DateOfBirth), new SqlParameter("@g",m.Gender),
                       new SqlParameter("@n",m.Nationality), new SqlParameter("@a",m.Address),
                       new SqlParameter("@cn",(object)m.ContactNumber??""),
                       new SqlParameter("@bg",(object)m.BloodGroup??""),
                       new SqlParameter("@w",m.IsWanted), new SqlParameter("@id",id) });
            return Ok(new ApiResponse<string>{ Success=true, Message="Updated" });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            DbHelper.Execute("DELETE FROM Criminals WHERE CriminalID=@id", new[]{ new SqlParameter("@id",id) });
            return Ok(new ApiResponse<string>{ Success=true, Message="Deleted" });
        }

        static Criminal MapCriminal(DataRow r) => new Criminal
        {
            CriminalID    = (int)r["CriminalID"],
            FullName      = r["FullName"].ToString(),
            CNIC          = r["CNIC"].ToString(),
            DateOfBirth   = Convert.ToDateTime(r["DateOfBirth"]),
            Gender        = r["Gender"].ToString(),
            Nationality   = r["Nationality"].ToString(),
            Address       = r["Address"].ToString(),
            ContactNumber = r["ContactNumber"] == DBNull.Value ? null : r["ContactNumber"].ToString(),
            BloodGroup    = r["BloodGroup"] == DBNull.Value ? null : r["BloodGroup"].ToString(),
            IsWanted      = Convert.ToBoolean(r["IsWanted"]),
            FingerprintRef= r["FingerprintRef"] == DBNull.Value ? null : r["FingerprintRef"].ToString(),
        };
    }

    // ─────────────────────────────────────────────────────────
    //  VICTIMS
    // ─────────────────────────────────────────────────────────
    [ApiController, Route("api/victims")]
    public class VictimsController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll([FromQuery] string search = "")
        {
            var dt = DbHelper.Query("SELECT * FROM Victims WHERE FullName LIKE @s OR CNIC LIKE @s OR Occupation LIKE @s ORDER BY VictimID",
                                    new[]{ new SqlParameter("@s",$"%{search}%") });
            var list = new List<Victim>();
            foreach (DataRow r in dt.Rows) list.Add(MapVictim(r));
            return Ok(new ApiResponse<List<Victim>>{ Success=true, Data=list, Total=list.Count });
        }

        [HttpPost]
        public IActionResult Create([FromBody] Victim m)
        {
            int id = DbHelper.Insert(
                "INSERT INTO Victims(FullName,CNIC,DateOfBirth,Gender,ContactNumber,Address,Occupation,InjuryStatus,EmergencyContact) VALUES(@fn,@c,@dob,@g,@cn,@a,@o,@i,@ec)",
                new[]{ new SqlParameter("@fn",m.FullName), new SqlParameter("@c",(object)m.CNIC??DBNull.Value),
                       new SqlParameter("@dob",(object)m.DateOfBirth??DBNull.Value),
                       new SqlParameter("@g",m.Gender), new SqlParameter("@cn",m.ContactNumber),
                       new SqlParameter("@a",m.Address), new SqlParameter("@o",(object)m.Occupation??""),
                       new SqlParameter("@i",m.InjuryStatus), new SqlParameter("@ec",(object)m.EmergencyContact??"") });
            return Ok(new ApiResponse<int>{ Success=true, Message="Victim added", Data=id });
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Victim m)
        {
            DbHelper.Execute(
                "UPDATE Victims SET FullName=@fn,CNIC=@c,Gender=@g,ContactNumber=@cn,Address=@a,Occupation=@o,InjuryStatus=@i WHERE VictimID=@id",
                new[]{ new SqlParameter("@fn",m.FullName), new SqlParameter("@c",(object)m.CNIC??DBNull.Value),
                       new SqlParameter("@g",m.Gender), new SqlParameter("@cn",m.ContactNumber),
                       new SqlParameter("@a",m.Address), new SqlParameter("@o",(object)m.Occupation??""),
                       new SqlParameter("@i",m.InjuryStatus), new SqlParameter("@id",id) });
            return Ok(new ApiResponse<string>{ Success=true, Message="Updated" });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            DbHelper.Execute("DELETE FROM Victims WHERE VictimID=@id", new[]{ new SqlParameter("@id",id) });
            return Ok(new ApiResponse<string>{ Success=true, Message="Deleted" });
        }

        static Victim MapVictim(DataRow r) => new Victim
        {
            VictimID       = (int)r["VictimID"],
            FullName       = r["FullName"].ToString(),
            CNIC           = r["CNIC"] == DBNull.Value ? null : r["CNIC"].ToString(),
            DateOfBirth    = r["DateOfBirth"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["DateOfBirth"]),
            Gender         = r["Gender"].ToString(),
            ContactNumber  = r["ContactNumber"].ToString(),
            Address        = r["Address"].ToString(),
            Occupation     = r["Occupation"] == DBNull.Value ? null : r["Occupation"].ToString(),
            InjuryStatus   = r["InjuryStatus"].ToString(),
            EmergencyContact=r["EmergencyContact"] == DBNull.Value ? null : r["EmergencyContact"].ToString(),
        };
    }

    // ─────────────────────────────────────────────────────────
    //  WITNESSES
    // ─────────────────────────────────────────────────────────
    [ApiController, Route("api/witnesses")]
    public class WitnessesController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll([FromQuery] string search = "")
        {
            var dt = DbHelper.Query("SELECT * FROM Witnesses WHERE FullName LIKE @s OR ContactNumber LIKE @s OR Relation LIKE @s ORDER BY WitnessID",
                                    new[]{ new SqlParameter("@s",$"%{search}%") });
            var list = new List<Witness>();
            foreach (DataRow r in dt.Rows) list.Add(MapWitness(r));
            return Ok(new ApiResponse<List<Witness>>{ Success=true, Data=list, Total=list.Count });
        }

        [HttpPost]
        public IActionResult Create([FromBody] Witness m)
        {
            int id = DbHelper.Insert(
                "INSERT INTO Witnesses(FullName,CNIC,ContactNumber,Address,Relation,IsAnonymous,ProtectionNeeded,Credibility) VALUES(@fn,@c,@cn,@a,@r,@ia,@pn,@cr)",
                new[]{ new SqlParameter("@fn",m.FullName), new SqlParameter("@c",(object)m.CNIC??DBNull.Value),
                       new SqlParameter("@cn",m.ContactNumber), new SqlParameter("@a",m.Address),
                       new SqlParameter("@r",(object)m.Relation??""), new SqlParameter("@ia",m.IsAnonymous),
                       new SqlParameter("@pn",m.ProtectionNeeded), new SqlParameter("@cr",m.Credibility) });
            return Ok(new ApiResponse<int>{ Success=true, Message="Witness added", Data=id });
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Witness m)
        {
            DbHelper.Execute(
                "UPDATE Witnesses SET FullName=@fn,ContactNumber=@cn,Address=@a,Relation=@r,IsAnonymous=@ia,ProtectionNeeded=@pn,Credibility=@cr WHERE WitnessID=@id",
                new[]{ new SqlParameter("@fn",m.FullName), new SqlParameter("@cn",m.ContactNumber),
                       new SqlParameter("@a",m.Address), new SqlParameter("@r",(object)m.Relation??""),
                       new SqlParameter("@ia",m.IsAnonymous), new SqlParameter("@pn",m.ProtectionNeeded),
                       new SqlParameter("@cr",m.Credibility), new SqlParameter("@id",id) });
            return Ok(new ApiResponse<string>{ Success=true, Message="Updated" });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            DbHelper.Execute("DELETE FROM Witnesses WHERE WitnessID=@id", new[]{ new SqlParameter("@id",id) });
            return Ok(new ApiResponse<string>{ Success=true, Message="Deleted" });
        }

        static Witness MapWitness(DataRow r) => new Witness
        {
            WitnessID        = (int)r["WitnessID"],
            FullName         = r["FullName"].ToString(),
            CNIC             = r["CNIC"] == DBNull.Value ? null : r["CNIC"].ToString(),
            ContactNumber    = r["ContactNumber"].ToString(),
            Address          = r["Address"].ToString(),
            Relation         = r["Relation"] == DBNull.Value ? null : r["Relation"].ToString(),
            IsAnonymous      = Convert.ToBoolean(r["IsAnonymous"]),
            ProtectionNeeded = Convert.ToBoolean(r["ProtectionNeeded"]),
            StatementDate    = r["StatementDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["StatementDate"]),
            Credibility      = r["Credibility"].ToString(),
        };
    }

    // ─────────────────────────────────────────────────────────
    //  CASES
    // ─────────────────────────────────────────────────────────
    [ApiController, Route("api/cases")]
    public class CasesController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll([FromQuery] string search = "", [FromQuery] string status = "")
        {
            string sql = @"SELECT c.*, ct.CrimeName, ps.StationName, o.FullName AS InvestigatorName
                           FROM Cases c
                           JOIN CrimeTypes ct ON c.CrimeTypeID=ct.CrimeTypeID
                           JOIN PoliceStations ps ON c.StationID=ps.StationID
                           JOIN Officers o ON c.InvestigatorID=o.OfficerID
                           WHERE (c.CaseNumber LIKE @s OR c.IncidentLocation LIKE @s OR ct.CrimeName LIKE @s)
                           " + (status!="" ? "AND c.Status=@st" : "") + @"
                           ORDER BY c.CaseID DESC";
            var prms = new List<SqlParameter>{ new SqlParameter("@s",$"%{search}%") };
            if (status != "") prms.Add(new SqlParameter("@st",status));
            var dt = DbHelper.Query(sql, prms.ToArray());
            var list = new List<Case>();
            foreach (DataRow r in dt.Rows) list.Add(MapCase(r));
            return Ok(new ApiResponse<List<Case>>{ Success=true, Data=list, Total=list.Count });
        }

        [HttpPost]
        public IActionResult Create([FromBody] Case m)
        {
            int id = DbHelper.Insert(
                "INSERT INTO Cases(CaseNumber,CrimeTypeID,StationID,InvestigatorID,IncidentDate,IncidentLocation,Status,FiledDate,CourtCaseNo,Remarks) VALUES(@cn,@ct,@sid,@inv,@id2,@loc,@st,GETDATE(),@cc,@rem)",
                new[]{ new SqlParameter("@cn",m.CaseNumber), new SqlParameter("@ct",m.CrimeTypeID),
                       new SqlParameter("@sid",m.StationID), new SqlParameter("@inv",m.InvestigatorID),
                       new SqlParameter("@id2",m.IncidentDate), new SqlParameter("@loc",m.IncidentLocation),
                       new SqlParameter("@st",m.Status), new SqlParameter("@cc",(object)m.CourtCaseNo??DBNull.Value),
                       new SqlParameter("@rem",(object)m.Remarks??DBNull.Value) });
            return Ok(new ApiResponse<int>{ Success=true, Message="Case filed", Data=id });
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Case m)
        {
            DbHelper.Execute(
                "UPDATE Cases SET CaseNumber=@cn,CrimeTypeID=@ct,StationID=@sid,InvestigatorID=@inv,IncidentDate=@id2,IncidentLocation=@loc,Status=@st,CourtCaseNo=@cc,Remarks=@rem WHERE CaseID=@id",
                new[]{ new SqlParameter("@cn",m.CaseNumber), new SqlParameter("@ct",m.CrimeTypeID),
                       new SqlParameter("@sid",m.StationID), new SqlParameter("@inv",m.InvestigatorID),
                       new SqlParameter("@id2",m.IncidentDate), new SqlParameter("@loc",m.IncidentLocation),
                       new SqlParameter("@st",m.Status), new SqlParameter("@cc",(object)m.CourtCaseNo??DBNull.Value),
                       new SqlParameter("@rem",(object)m.Remarks??DBNull.Value), new SqlParameter("@id",id) });
            return Ok(new ApiResponse<string>{ Success=true, Message="Case updated" });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            DbHelper.Execute("DELETE FROM Cases WHERE CaseID=@id", new[]{ new SqlParameter("@id",id) });
            return Ok(new ApiResponse<string>{ Success=true, Message="Case deleted" });
        }

        static Case MapCase(DataRow r) => new Case
        {
            CaseID           = (int)r["CaseID"],
            CaseNumber       = r["CaseNumber"].ToString(),
            CrimeTypeID      = (int)r["CrimeTypeID"],
            StationID        = (int)r["StationID"],
            InvestigatorID   = (int)r["InvestigatorID"],
            IncidentDate     = Convert.ToDateTime(r["IncidentDate"]),
            IncidentLocation = r["IncidentLocation"].ToString(),
            Status           = r["Status"].ToString(),
            FiledDate        = Convert.ToDateTime(r["FiledDate"]),
            CourtCaseNo      = r["CourtCaseNo"] == DBNull.Value ? null : r["CourtCaseNo"].ToString(),
            Remarks          = r["Remarks"] == DBNull.Value ? null : r["Remarks"].ToString(),
            CrimeName        = r.Table.Columns.Contains("CrimeName") ? r["CrimeName"].ToString() : "",
            StationName      = r.Table.Columns.Contains("StationName") ? r["StationName"].ToString() : "",
            InvestigatorName = r.Table.Columns.Contains("InvestigatorName") ? r["InvestigatorName"].ToString() : "",
        };
    }

    // ─────────────────────────────────────────────────────────
    //  ARRESTS
    // ─────────────────────────────────────────────────────────
    [ApiController, Route("api/arrests")]
    public class ArrestsController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll([FromQuery] string search = "")
        {
            string sql = @"SELECT a.*, cr.FullName AS CriminalName, o.FullName AS OfficerName, c.CaseNumber
                           FROM Arrests a
                           JOIN Criminals cr ON a.CriminalID=cr.CriminalID
                           JOIN Officers o ON a.ArrestingOfficerID=o.OfficerID
                           JOIN Cases c ON a.CaseID=c.CaseID
                           WHERE cr.FullName LIKE @s OR a.CustodyStatus LIKE @s OR a.ArrestLocation LIKE @s
                           ORDER BY a.ArrestID DESC";
            var dt = DbHelper.Query(sql, new[]{ new SqlParameter("@s",$"%{search}%") });
            var list = new List<Arrest>();
            foreach (DataRow r in dt.Rows) list.Add(MapArrest(r));
            return Ok(new ApiResponse<List<Arrest>>{ Success=true, Data=list, Total=list.Count });
        }

        [HttpPost]
        public IActionResult Create([FromBody] Arrest m)
        {
            int id = DbHelper.Insert(
                "INSERT INTO Arrests(CriminalID,CaseID,ArrestingOfficerID,ArrestDate,ArrestLocation,ChargeSection,CustodyStatus,JailName,Remarks) VALUES(@cid,@caseid,@oid,@ad,@al,@cs,@cust,@jail,@rem)",
                new[]{ new SqlParameter("@cid",m.CriminalID), new SqlParameter("@caseid",m.CaseID),
                       new SqlParameter("@oid",m.ArrestingOfficerID), new SqlParameter("@ad",m.ArrestDate),
                       new SqlParameter("@al",m.ArrestLocation), new SqlParameter("@cs",m.ChargeSection),
                       new SqlParameter("@cust",m.CustodyStatus), new SqlParameter("@jail",(object)m.JailName??DBNull.Value),
                       new SqlParameter("@rem",(object)m.Remarks??DBNull.Value) });
            return Ok(new ApiResponse<int>{ Success=true, Message="Arrest recorded", Data=id });
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Arrest m)
        {
            DbHelper.Execute(
                "UPDATE Arrests SET CriminalID=@cid,CaseID=@caseid,ArrestingOfficerID=@oid,ArrestDate=@ad,ArrestLocation=@al,ChargeSection=@cs,CustodyStatus=@cust,JailName=@jail WHERE ArrestID=@id",
                new[]{ new SqlParameter("@cid",m.CriminalID), new SqlParameter("@caseid",m.CaseID),
                       new SqlParameter("@oid",m.ArrestingOfficerID), new SqlParameter("@ad",m.ArrestDate),
                       new SqlParameter("@al",m.ArrestLocation), new SqlParameter("@cs",m.ChargeSection),
                       new SqlParameter("@cust",m.CustodyStatus), new SqlParameter("@jail",(object)m.JailName??DBNull.Value),
                       new SqlParameter("@id",id) });
            return Ok(new ApiResponse<string>{ Success=true, Message="Updated" });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            DbHelper.Execute("DELETE FROM Arrests WHERE ArrestID=@id", new[]{ new SqlParameter("@id",id) });
            return Ok(new ApiResponse<string>{ Success=true, Message="Deleted" });
        }

        static Arrest MapArrest(DataRow r) => new Arrest
        {
            ArrestID           = (int)r["ArrestID"],
            CriminalID         = (int)r["CriminalID"],
            CaseID             = (int)r["CaseID"],
            ArrestingOfficerID = (int)r["ArrestingOfficerID"],
            ArrestDate         = Convert.ToDateTime(r["ArrestDate"]),
            ArrestLocation     = r["ArrestLocation"].ToString(),
            ChargeSection      = r["ChargeSection"].ToString(),
            CustodyStatus      = r["CustodyStatus"].ToString(),
            JailName           = r["JailName"] == DBNull.Value ? null : r["JailName"].ToString(),
            Remarks            = r["Remarks"] == DBNull.Value ? null : r["Remarks"].ToString(),
            CriminalName       = r.Table.Columns.Contains("CriminalName") ? r["CriminalName"].ToString() : "",
            OfficerName        = r.Table.Columns.Contains("OfficerName") ? r["OfficerName"].ToString() : "",
            CaseNumber         = r.Table.Columns.Contains("CaseNumber") ? r["CaseNumber"].ToString() : "",
        };
    }

    // ─────────────────────────────────────────────────────────
    //  EVIDENCE
    // ─────────────────────────────────────────────────────────
    [ApiController, Route("api/evidence")]
    public class EvidenceController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll([FromQuery] string search = "")
        {
            string sql = @"SELECT e.*, c.CaseNumber, o.FullName AS OfficerName
                           FROM Evidence e
                           JOIN Cases c ON e.CaseID=c.CaseID
                           JOIN Officers o ON e.CollectedByID=o.OfficerID
                           WHERE e.EvidenceType LIKE @s OR e.Description LIKE @s OR e.Status LIKE @s
                           ORDER BY e.EvidenceID DESC";
            var dt = DbHelper.Query(sql, new[]{ new SqlParameter("@s",$"%{search}%") });
            var list = new List<Evidence>();
            foreach (DataRow r in dt.Rows) list.Add(MapEvidence(r));
            return Ok(new ApiResponse<List<Evidence>>{ Success=true, Data=list, Total=list.Count });
        }

        [HttpPost]
        public IActionResult Create([FromBody] Evidence m)
        {
            int id = DbHelper.Insert(
                "INSERT INTO Evidence(CaseID,EvidenceType,Description,CollectedByID,CollectionDate,StorageLocation,Status) VALUES(@cid,@et,@d,@oid,@cd,@sl,@st)",
                new[]{ new SqlParameter("@cid",m.CaseID), new SqlParameter("@et",m.EvidenceType),
                       new SqlParameter("@d",m.Description), new SqlParameter("@oid",m.CollectedByID),
                       new SqlParameter("@cd",m.CollectionDate), new SqlParameter("@sl",m.StorageLocation),
                       new SqlParameter("@st",m.Status) });
            return Ok(new ApiResponse<int>{ Success=true, Message="Evidence logged", Data=id });
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Evidence m)
        {
            DbHelper.Execute(
                "UPDATE Evidence SET EvidenceType=@et,Description=@d,StorageLocation=@sl,Status=@st WHERE EvidenceID=@id",
                new[]{ new SqlParameter("@et",m.EvidenceType), new SqlParameter("@d",m.Description),
                       new SqlParameter("@sl",m.StorageLocation), new SqlParameter("@st",m.Status),
                       new SqlParameter("@id",id) });
            return Ok(new ApiResponse<string>{ Success=true, Message="Updated" });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            DbHelper.Execute("DELETE FROM Evidence WHERE EvidenceID=@id", new[]{ new SqlParameter("@id",id) });
            return Ok(new ApiResponse<string>{ Success=true, Message="Deleted" });
        }

        static Evidence MapEvidence(DataRow r) => new Evidence
        {
            EvidenceID     = (int)r["EvidenceID"],
            CaseID         = (int)r["CaseID"],
            EvidenceType   = r["EvidenceType"].ToString(),
            Description    = r["Description"].ToString(),
            CollectedByID  = (int)r["CollectedByID"],
            CollectionDate = Convert.ToDateTime(r["CollectionDate"]),
            StorageLocation= r["StorageLocation"].ToString(),
            Status         = r["Status"].ToString(),
            CaseNumber     = r.Table.Columns.Contains("CaseNumber") ? r["CaseNumber"].ToString() : "",
            OfficerName    = r.Table.Columns.Contains("OfficerName") ? r["OfficerName"].ToString() : "",
        };
    }

    // ─────────────────────────────────────────────────────────
    //  MOST WANTED
    // ─────────────────────────────────────────────────────────
    [ApiController, Route("api/wanted")]
    public class MostWantedController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll([FromQuery] string search = "")
        {
            string sql = @"SELECT mw.*, cr.FullName AS CriminalName, o.FullName AS OfficerName
                           FROM MostWantedList mw
                           JOIN Criminals cr ON mw.CriminalID=cr.CriminalID
                           JOIN Officers o ON mw.AddedByOfficerID=o.OfficerID
                           WHERE cr.FullName LIKE @s OR mw.DangerLevel LIKE @s OR mw.Status LIKE @s
                           ORDER BY mw.WantedID DESC";
            var dt = DbHelper.Query(sql, new[]{ new SqlParameter("@s",$"%{search}%") });
            var list = new List<MostWanted>();
            foreach (DataRow r in dt.Rows) list.Add(MapWanted(r));
            return Ok(new ApiResponse<List<MostWanted>>{ Success=true, Data=list, Total=list.Count });
        }

        [HttpPost]
        public IActionResult Create([FromBody] MostWanted m)
        {
            int id = DbHelper.Insert(
                "INSERT INTO MostWantedList(CriminalID,AddedDate,AddedByOfficerID,DangerLevel,Reward,LastSeenLocation,LastSeenDate,Status,ReasonForListing) VALUES(@cid,GETDATE(),@oid,@dl,@r,@ls,@ld,@st,@reason)",
                new[]{ new SqlParameter("@cid",m.CriminalID), new SqlParameter("@oid",m.AddedByOfficerID),
                       new SqlParameter("@dl",m.DangerLevel), new SqlParameter("@r",(object)m.Reward??DBNull.Value),
                       new SqlParameter("@ls",(object)m.LastSeenLocation??DBNull.Value),
                       new SqlParameter("@ld",(object)m.LastSeenDate??DBNull.Value),
                       new SqlParameter("@st",m.Status), new SqlParameter("@reason",m.ReasonForListing) });
            return Ok(new ApiResponse<int>{ Success=true, Message="Added to wanted list", Data=id });
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] MostWanted m)
        {
            DbHelper.Execute(
                "UPDATE MostWantedList SET DangerLevel=@dl,Reward=@r,LastSeenLocation=@ls,LastSeenDate=@ld,Status=@st WHERE WantedID=@id",
                new[]{ new SqlParameter("@dl",m.DangerLevel), new SqlParameter("@r",(object)m.Reward??DBNull.Value),
                       new SqlParameter("@ls",(object)m.LastSeenLocation??DBNull.Value),
                       new SqlParameter("@ld",(object)m.LastSeenDate??DBNull.Value),
                       new SqlParameter("@st",m.Status), new SqlParameter("@id",id) });
            return Ok(new ApiResponse<string>{ Success=true, Message="Updated" });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            DbHelper.Execute("DELETE FROM MostWantedList WHERE WantedID=@id", new[]{ new SqlParameter("@id",id) });
            return Ok(new ApiResponse<string>{ Success=true, Message="Removed from wanted list" });
        }

        static MostWanted MapWanted(DataRow r) => new MostWanted
        {
            WantedID         = (int)r["WantedID"],
            CriminalID       = (int)r["CriminalID"],
            AddedDate        = Convert.ToDateTime(r["AddedDate"]),
            AddedByOfficerID = (int)r["AddedByOfficerID"],
            DangerLevel      = r["DangerLevel"].ToString(),
            Reward           = r["Reward"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(r["Reward"]),
            LastSeenLocation = r["LastSeenLocation"] == DBNull.Value ? null : r["LastSeenLocation"].ToString(),
            LastSeenDate     = r["LastSeenDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["LastSeenDate"]),
            Status           = r["Status"].ToString(),
            ReasonForListing = r["ReasonForListing"].ToString(),
            CriminalName     = r.Table.Columns.Contains("CriminalName") ? r["CriminalName"].ToString() : "",
            OfficerName      = r.Table.Columns.Contains("OfficerName") ? r["OfficerName"].ToString() : "",
        };
    }

    // ─────────────────────────────────────────────────────────
    //  VEHICLES
    // ─────────────────────────────────────────────────────────
    [ApiController, Route("api/vehicles")]
    public class VehiclesController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll([FromQuery] string search = "")
        {
            var dt = DbHelper.Query("SELECT * FROM Vehicles WHERE RegistrationNo LIKE @s OR Make LIKE @s OR Model LIKE @s OR OwnerName LIKE @s ORDER BY VehicleID",
                                    new[]{ new SqlParameter("@s",$"%{search}%") });
            var list = new List<Vehicle>();
            foreach (DataRow r in dt.Rows) list.Add(MapVehicle(r));
            return Ok(new ApiResponse<List<Vehicle>>{ Success=true, Data=list, Total=list.Count });
        }

        [HttpPost]
        public IActionResult Create([FromBody] Vehicle m)
        {
            int id = DbHelper.Insert(
                "INSERT INTO Vehicles(RegistrationNo,VehicleType,Make,Model,Color,OwnerName,OwnerCNIC,EngineNumber,ChassisNumber,IsStolen) VALUES(@rn,@vt,@mk,@md,@c,@on,@oc,@en,@cn,@st)",
                new[]{ new SqlParameter("@rn",m.RegistrationNo), new SqlParameter("@vt",m.VehicleType),
                       new SqlParameter("@mk",m.Make), new SqlParameter("@md",m.Model),
                       new SqlParameter("@c",m.Color), new SqlParameter("@on",m.OwnerName),
                       new SqlParameter("@oc",m.OwnerCNIC), new SqlParameter("@en",m.EngineNumber),
                       new SqlParameter("@cn",m.ChassisNumber), new SqlParameter("@st",m.IsStolen) });
            return Ok(new ApiResponse<int>{ Success=true, Message="Vehicle registered", Data=id });
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Vehicle m)
        {
            DbHelper.Execute(
                "UPDATE Vehicles SET RegistrationNo=@rn,VehicleType=@vt,Make=@mk,Model=@md,Color=@c,OwnerName=@on,IsStolen=@st WHERE VehicleID=@id",
                new[]{ new SqlParameter("@rn",m.RegistrationNo), new SqlParameter("@vt",m.VehicleType),
                       new SqlParameter("@mk",m.Make), new SqlParameter("@md",m.Model),
                       new SqlParameter("@c",m.Color), new SqlParameter("@on",m.OwnerName),
                       new SqlParameter("@st",m.IsStolen), new SqlParameter("@id",id) });
            return Ok(new ApiResponse<string>{ Success=true, Message="Updated" });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            DbHelper.Execute("DELETE FROM Vehicles WHERE VehicleID=@id", new[]{ new SqlParameter("@id",id) });
            return Ok(new ApiResponse<string>{ Success=true, Message="Deleted" });
        }

        static Vehicle MapVehicle(DataRow r) => new Vehicle
        {
            VehicleID      = (int)r["VehicleID"],
            RegistrationNo = r["RegistrationNo"].ToString(),
            VehicleType    = r["VehicleType"].ToString(),
            Make           = r["Make"].ToString(),
            Model          = r["Model"].ToString(),
            Color          = r["Color"].ToString(),
            OwnerName      = r["OwnerName"].ToString(),
            OwnerCNIC      = r["OwnerCNIC"].ToString(),
            EngineNumber   = r["EngineNumber"].ToString(),
            ChassisNumber  = r["ChassisNumber"].ToString(),
            IsStolen       = Convert.ToBoolean(r["IsStolen"]),
        };
    }

    // ─────────────────────────────────────────────────────────
    //  WEAPONS
    // ─────────────────────────────────────────────────────────
    [ApiController, Route("api/weapons")]
    public class WeaponsController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll([FromQuery] string search = "")
        {
            var dt = DbHelper.Query("SELECT * FROM Weapons WHERE WeaponType LIKE @s OR Make LIKE @s OR RecoveryStatus LIKE @s ORDER BY WeaponID",
                                    new[]{ new SqlParameter("@s",$"%{search}%") });
            var list = new List<Weapon>();
            foreach (DataRow r in dt.Rows) list.Add(MapWeapon(r));
            return Ok(new ApiResponse<List<Weapon>>{ Success=true, Data=list, Total=list.Count });
        }

        [HttpPost]
        public IActionResult Create([FromBody] Weapon m)
        {
            int id = DbHelper.Insert(
                "INSERT INTO Weapons(WeaponType,Make,SerialNumber,IsLicensed,RecoveryStatus,StorageLocation,Description) VALUES(@wt,@mk,@sn,@il,@rs,@sl,@d)",
                new[]{ new SqlParameter("@wt",m.WeaponType), new SqlParameter("@mk",(object)m.Make??DBNull.Value),
                       new SqlParameter("@sn",(object)m.SerialNumber??DBNull.Value),
                       new SqlParameter("@il",m.IsLicensed), new SqlParameter("@rs",m.RecoveryStatus),
                       new SqlParameter("@sl",(object)m.StorageLocation??DBNull.Value),
                       new SqlParameter("@d",(object)m.Description??DBNull.Value) });
            return Ok(new ApiResponse<int>{ Success=true, Message="Weapon logged", Data=id });
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Weapon m)
        {
            DbHelper.Execute(
                "UPDATE Weapons SET WeaponType=@wt,Make=@mk,IsLicensed=@il,RecoveryStatus=@rs,StorageLocation=@sl,Description=@d WHERE WeaponID=@id",
                new[]{ new SqlParameter("@wt",m.WeaponType), new SqlParameter("@mk",(object)m.Make??DBNull.Value),
                       new SqlParameter("@il",m.IsLicensed), new SqlParameter("@rs",m.RecoveryStatus),
                       new SqlParameter("@sl",(object)m.StorageLocation??DBNull.Value),
                       new SqlParameter("@d",(object)m.Description??DBNull.Value), new SqlParameter("@id",id) });
            return Ok(new ApiResponse<string>{ Success=true, Message="Updated" });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            DbHelper.Execute("DELETE FROM Weapons WHERE WeaponID=@id", new[]{ new SqlParameter("@id",id) });
            return Ok(new ApiResponse<string>{ Success=true, Message="Deleted" });
        }

        static Weapon MapWeapon(DataRow r) => new Weapon
        {
            WeaponID        = (int)r["WeaponID"],
            WeaponType      = r["WeaponType"].ToString(),
            Make            = r["Make"] == DBNull.Value ? null : r["Make"].ToString(),
            SerialNumber    = r["SerialNumber"] == DBNull.Value ? null : r["SerialNumber"].ToString(),
            IsLicensed      = Convert.ToBoolean(r["IsLicensed"]),
            RecoveryStatus  = r["RecoveryStatus"].ToString(),
            StorageLocation = r["StorageLocation"] == DBNull.Value ? null : r["StorageLocation"].ToString(),
            Description     = r["Description"] == DBNull.Value ? null : r["Description"].ToString(),
        };
    }

    // ─────────────────────────────────────────────────────────
    //  DASHBOARD STATS
    // ─────────────────────────────────────────────────────────
    [ApiController, Route("api/dashboard")]
    public class DashboardController : ControllerBase
    {
        [HttpGet("stats")]
        public IActionResult GetStats()
        {
            var stats = new
            {
                TotalCases      = GetCount("SELECT COUNT(*) FROM Cases"),
                OpenCases       = GetCount("SELECT COUNT(*) FROM Cases WHERE Status='Open'"),
                UnderInvest     = GetCount("SELECT COUNT(*) FROM Cases WHERE Status='Under Investigation'"),
                ClosedCases     = GetCount("SELECT COUNT(*) FROM Cases WHERE Status='Closed'"),
                TotalCriminals  = GetCount("SELECT COUNT(*) FROM Criminals"),
                WantedCriminals = GetCount("SELECT COUNT(*) FROM Criminals WHERE IsWanted=1"),
                TotalOfficers   = GetCount("SELECT COUNT(*) FROM Officers WHERE IsActive=1"),
                TotalStations   = GetCount("SELECT COUNT(*) FROM PoliceStations"),
                TotalArrests    = GetCount("SELECT COUNT(*) FROM Arrests"),
                InCustody       = GetCount("SELECT COUNT(*) FROM Arrests WHERE CustodyStatus='In Custody'"),
                TotalEvidence   = GetCount("SELECT COUNT(*) FROM Evidence"),
                ActiveBail      = GetCount("SELECT COUNT(*) FROM Bail WHERE Status='Active'"),
                TotalGoals      = GetCount("SELECT COUNT(*) FROM GoalLog"),
            };
            return Ok(new ApiResponse<object>{ Success=true, Data=stats });
        }

        static int GetCount(string sql)
        {
            try { return Convert.ToInt32(DbHelper.Query(sql).Rows[0][0]); }
            catch { return 0; }
        }
    }
}
