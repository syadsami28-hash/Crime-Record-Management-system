// ═══════════════════════════════════════════════════════════════
//  Models.cs  —  C# Model Classes for all 16 database tables
// ═══════════════════════════════════════════════════════════════
using System;

namespace CrimeRecordSystem.Models
{
    public class PoliceStation
    {
        public int    StationID       { get; set; }
        public string StationName     { get; set; }
        public string City            { get; set; }
        public string District        { get; set; }
        public string Address         { get; set; }
        public string ContactNumber   { get; set; }
        public string StationCode     { get; set; }
        public string InchargeOfficer { get; set; }
        public DateTime EstablishedDate { get; set; }
        public string Province        { get; set; }
    }

    public class CrimeType
    {
        public int    CrimeTypeID    { get; set; }
        public string CrimeName      { get; set; }
        public string Severity       { get; set; }
        public string PenalCode      { get; set; }
        public int    MaxSentenceYrs { get; set; }
        public bool   IsBailable     { get; set; }
        public string Description    { get; set; }
    }

    public class Officer
    {
        public int      OfficerID     { get; set; }
        public string   BadgeNumber   { get; set; }
        public string   FullName      { get; set; }
        public string   Rank          { get; set; }
        public string   CNIC          { get; set; }
        public string   ContactNumber { get; set; }
        public int      StationID     { get; set; }
        public DateTime JoiningDate   { get; set; }
        public string   Gender        { get; set; }
        public decimal  Salary        { get; set; }
        public bool     IsActive      { get; set; }
        // joined display
        public string   StationName   { get; set; }
    }

    public class Criminal
    {
        public int      CriminalID     { get; set; }
        public string   FullName       { get; set; }
        public string   CNIC           { get; set; }
        public DateTime DateOfBirth    { get; set; }
        public string   Gender         { get; set; }
        public string   Nationality    { get; set; }
        public string   Address        { get; set; }
        public string   ContactNumber  { get; set; }
        public string   BloodGroup     { get; set; }
        public bool     IsWanted       { get; set; }
        public string   Photo          { get; set; }
        public string   FingerprintRef { get; set; }
    }

    public class Victim
    {
        public int      VictimID        { get; set; }
        public string   FullName        { get; set; }
        public string   CNIC            { get; set; }
        public DateTime? DateOfBirth    { get; set; }
        public string   Gender          { get; set; }
        public string   ContactNumber   { get; set; }
        public string   Address         { get; set; }
        public string   Occupation      { get; set; }
        public string   InjuryStatus    { get; set; }
        public string   EmergencyContact{ get; set; }
    }

    public class Witness
    {
        public int      WitnessID        { get; set; }
        public string   FullName         { get; set; }
        public string   CNIC             { get; set; }
        public string   ContactNumber    { get; set; }
        public string   Address          { get; set; }
        public string   Relation         { get; set; }
        public bool     IsAnonymous      { get; set; }
        public bool     ProtectionNeeded { get; set; }
        public DateTime? StatementDate   { get; set; }
        public string   Credibility      { get; set; }
    }

    public class Vehicle
    {
        public int    VehicleID     { get; set; }
        public string RegistrationNo{ get; set; }
        public string VehicleType   { get; set; }
        public string Make          { get; set; }
        public string Model         { get; set; }
        public string Color         { get; set; }
        public string OwnerName     { get; set; }
        public string OwnerCNIC     { get; set; }
        public string EngineNumber  { get; set; }
        public string ChassisNumber { get; set; }
        public bool   IsStolen      { get; set; }
    }

    public class Weapon
    {
        public int    WeaponID       { get; set; }
        public string WeaponType     { get; set; }
        public string Make           { get; set; }
        public string SerialNumber   { get; set; }
        public string LicenseNumber  { get; set; }
        public bool   IsLicensed     { get; set; }
        public string RecoveryStatus { get; set; }
        public string StorageLocation{ get; set; }
        public string Description    { get; set; }
    }

    public class Case
    {
        public int      CaseID           { get; set; }
        public string   CaseNumber       { get; set; }
        public int      CrimeTypeID      { get; set; }
        public int      StationID        { get; set; }
        public int      InvestigatorID   { get; set; }
        public DateTime IncidentDate     { get; set; }
        public string   IncidentLocation { get; set; }
        public string   Status           { get; set; }
        public DateTime FiledDate        { get; set; }
        public string   CourtCaseNo      { get; set; }
        public string   Remarks          { get; set; }
        // joined display
        public string   CrimeName        { get; set; }
        public string   StationName      { get; set; }
        public string   InvestigatorName { get; set; }
    }

    public class FIR
    {
        public int      FIRID            { get; set; }
        public string   FIRNumber        { get; set; }
        public int      CaseID           { get; set; }
        public int      VictimID         { get; set; }
        public int      RecordedByID     { get; set; }
        public DateTime FiledDate        { get; set; }
        public string   ComplainantName  { get; set; }
        public string   ComplainantCNIC  { get; set; }
        public string   Narration        { get; set; }
        public bool     IsApproved       { get; set; }
        // joined
        public string   CaseNumber       { get; set; }
        public string   VictimName       { get; set; }
        public string   OfficerName      { get; set; }
    }

    public class Arrest
    {
        public int      ArrestID           { get; set; }
        public int      CriminalID         { get; set; }
        public int      CaseID             { get; set; }
        public int      ArrestingOfficerID { get; set; }
        public DateTime ArrestDate         { get; set; }
        public string   ArrestLocation     { get; set; }
        public string   ChargeSection      { get; set; }
        public string   CustodyStatus      { get; set; }
        public string   JailName           { get; set; }
        public string   Remarks            { get; set; }
        // joined
        public string   CriminalName       { get; set; }
        public string   OfficerName        { get; set; }
        public string   CaseNumber         { get; set; }
    }

    public class Bail
    {
        public int      BailID       { get; set; }
        public int      ArrestID     { get; set; }
        public decimal  BailAmount   { get; set; }
        public DateTime GrantedDate  { get; set; }
        public string   SuretyName   { get; set; }
        public string   SuretyCNIC   { get; set; }
        public string   CourtName    { get; set; }
        public string   JudgeName    { get; set; }
        public DateTime ExpiryDate   { get; set; }
        public string   Status       { get; set; }
    }

    public class Evidence
    {
        public int      EvidenceID     { get; set; }
        public int      CaseID         { get; set; }
        public string   EvidenceType   { get; set; }
        public string   Description    { get; set; }
        public int      CollectedByID  { get; set; }
        public DateTime CollectionDate { get; set; }
        public string   StorageLocation{ get; set; }
        public string   ChainOfCustody { get; set; }
        public string   Status         { get; set; }
        public int?     WeaponID       { get; set; }
        public int?     VehicleID      { get; set; }
        // joined
        public string   CaseNumber     { get; set; }
        public string   OfficerName    { get; set; }
    }

    public class MostWanted
    {
        public int      WantedID         { get; set; }
        public int      CriminalID       { get; set; }
        public DateTime AddedDate        { get; set; }
        public int      AddedByOfficerID { get; set; }
        public string   DangerLevel      { get; set; }
        public decimal? Reward           { get; set; }
        public string   LastSeenLocation { get; set; }
        public DateTime? LastSeenDate    { get; set; }
        public string   Status           { get; set; }
        public string   ReasonForListing { get; set; }
        // joined
        public string   CriminalName     { get; set; }
        public string   OfficerName      { get; set; }
    }

    public class CaseWitness
    {
        public int      CaseWitnessID  { get; set; }
        public int      CaseID         { get; set; }
        public int      WitnessID      { get; set; }
        public bool     StatementGiven { get; set; }
        public DateTime? StatementDate { get; set; }
        public bool     CourtAppearance{ get; set; }
        // joined
        public string   CaseNumber     { get; set; }
        public string   WitnessName    { get; set; }
    }

    public class CaseCriminal
    {
        public int      CaseCriminalID { get; set; }
        public int      CaseID         { get; set; }
        public int      CriminalID     { get; set; }
        public string   Role           { get; set; }
        public bool     ConfirmedGuilty{ get; set; }
        public DateTime AddedDate      { get; set; }
        // joined
        public string   CaseNumber     { get; set; }
        public string   CriminalName   { get; set; }
    }

    // ── API response wrapper ──────────────────────────────────
    public class ApiResponse<T>
    {
        public bool   Success { get; set; }
        public string Message { get; set; }
        public T      Data    { get; set; }
        public int    Total   { get; set; }
    }
}
