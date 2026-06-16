namespace Mitel.AgentIntegration.Sdk;

using System.Text.Json.Serialization;

public sealed class UserInformation
{
    public string? __type { get; set; }
    public int LoggedOn { get; set; }
    public string? LoginID { get; set; }
    public string? UserName { get; set; }
    public string? ExtensionNumber { get; set; }
    public string? Extension
    {
        get => ExtensionNumber;
        set => ExtensionNumber = value;
    }
    public bool ReadyStatus { get; set; }
    public bool EmailReadyStatus { get; set; }
    public bool OpenMediaReadyStatus { get; set; }
    public bool ChatReadyStatus { get; set; }
    public int OASID { get; set; }
    public string? OASServerName { get; set; }
    public int RecordID { get; set; }
    public int VoiceNotReadyReasonID { get; set; }
    public string? VoiceNotReadyReasonString { get; set; }
    public string? VoiceNotReadyReasonName
    {
        get => VoiceNotReadyReasonString;
        set => VoiceNotReadyReasonString = value;
    }
    public string? PhoneIPAddress { get; set; }
}

public sealed class Call
{
    public string? __type { get; set; }
    public int ID { get; set; }
    public string? PhoneNumber { get; set; }
    public string? CallerName { get; set; }
    [JsonConverter(typeof(TolerantStringEnumConverter<SessionState>))]
    public SessionState State { get; set; }
    public string? StateDescription { get; set; }
    public bool Incoming { get; set; }
    public bool CanAnswer { get; set; }
    public bool CanHangup { get; set; }
    public bool CanHold { get; set; }
    public bool CanRetrieve { get; set; }
    public bool CanDeflect { get; set; }
    public bool CanReject { get; set; }
    public string? CalledNumber { get; set; }
    [JsonConverter(typeof(FlexibleDateTimeOffsetConverter))]
    public DateTimeOffset? StartTime { get; set; }
    [JsonConverter(typeof(FlexibleDateTimeOffsetConverter))]
    public DateTimeOffset? ConnectedTime { get; set; }
    [JsonConverter(typeof(FlexibleDateTimeOffsetConverter))]
    public DateTimeOffset? EndTime { get; set; }
    public CallInformation? CallInfo { get; set; }
    public CallInformation? ConsultingCallInfo { get; set; }
    public CampaignCallInformation? CampaignCallInfo { get; set; }
    public bool IsCampaignCall { get; set; }
    [JsonConverter(typeof(TolerantStringEnumConverter<CallRecordingState>))]
    public CallRecordingState RecordingState { get; set; }
    public string? PrivateData { get; set; }
    public string[] IVRLabels { get; set; } = [];
    public string[] IVRData { get; set; } = [];
    [JsonConverter(typeof(TolerantStringEnumConverter<CallType>))]
    public CallType Type { get; set; }
}

public sealed class CallInformation
{
    public string? __type { get; set; }
    public string? CallingNumber { get; set; }
    public string? GroupName { get; set; }
    public int QueueDuration { get; set; }
    public string[] IVRData { get; set; } = [];
    public string[] IVRLabels { get; set; } = [];
    public string? IVRDataString { get; set; }
    public string? IVRLabelString { get; set; }
}

public sealed class CampaignCallInformation
{
    public string? __type { get; set; }
    public string? DialedNumber { get; set; }
    public int CampaignID { get; set; }
    public string? CampaignName { get; set; }
    public int CustomerID { get; set; }
    public string? CustomerName { get; set; }
    public string? Comment { get; set; }
    public int CallStatus { get; set; }
    public CampaignCustomerField[] Fields { get; set; } = [];
}

public sealed class CampaignCustomerField
{
    public string? __type { get; set; }
    public string? Label { get; set; }
    public string? Data { get; set; }
}

public sealed class Email
{
    public string? __type { get; set; }
    public int ID { get; set; }
    public string? SenderEmailAddress { get; set; }
    public string? Subject { get; set; }
    public string? BodyText { get; set; }
    public string? GroupName { get; set; }
    [JsonConverter(typeof(TolerantStringEnumConverter<SessionState>))]
    public SessionState State { get; set; }
    public string? StateDescription { get; set; }
}

public sealed class SMS
{
    public string? __type { get; set; }
    public int ID { get; set; }
    public string? Number { get; set; }
    public string? Message { get; set; }
    public string? GroupName { get; set; }
    [JsonConverter(typeof(TolerantStringEnumConverter<SessionState>))]
    public SessionState State { get; set; }
    public string? StateDescription { get; set; }
}

public sealed class OpenMedia
{
    public string? __type { get; set; }
    public int ID { get; set; }
    [JsonConverter(typeof(TolerantStringEnumConverter<SessionState>))]
    public SessionState State { get; set; }
    public string? StateDescription { get; set; }
    public CallInformation? CallInfo { get; set; }
}

public sealed class Chat
{
    public string? __type { get; set; }
    public int ID { get; set; }
    public string? GroupName { get; set; }
    public string? CustomerName { get; set; }
    public string? CustomerID { get; set; }
    public string? EmailAddress { get; set; }
    public string? PhoneNumber { get; set; }
    [JsonConverter(typeof(TolerantStringEnumConverter<SessionState>))]
    public SessionState State { get; set; }
    public string? StateDescription { get; set; }
    public string? PrivateData { get; set; }
}

public sealed class DispatchPersonalCall
{
    public string? __type { get; set; }
    public int ID { get; set; }
    public string? Number { get; set; }
    public int PreferredAgentID { get; set; }
    public string? PreferredAgentName { get; set; }
    public int ServiceGroupID { get; set; }
    public bool GeneralCall { get; set; }
    public string? IVR { get; set; }
    public string[] IVRData { get; set; } = [];
    public string[] IVRLabels { get; set; } = [];
    public string? IVRDataString { get; set; }
    public string? IVRLabelString { get; set; }
}

public sealed class DispatchCommonHoldCall
{
    public string? __type { get; set; }
    public int ID { get; set; }
    public string? Number { get; set; }
    public int ReservedAgentID { get; set; }
    public string? ReservedAgentName { get; set; }
    public string? IVR { get; set; }
    public string[] IVRData { get; set; } = [];
    public string[] IVRLabels { get; set; } = [];
    public string? IVRDataString { get; set; }
    public string? IVRLabelString { get; set; }
}

public sealed class DispatchVoiceCall
{
    public string? __type { get; set; }
    public int ID { get; set; }
    public int ReservedAgentID { get; set; }
    public string? ReservedAgentName { get; set; }
    public int ServiceGroupID { get; set; }
    public string? Number { get; set; }
    public string? CalledNumber { get; set; }
    public string? IVR { get; set; }
    public string[] IVRData { get; set; } = [];
    public string[] IVRLabels { get; set; } = [];
    public string? IVRDataString { get; set; }
    public string? IVRLabelString { get; set; }
}

public sealed class DispatchEmail
{
    public string? __type { get; set; }
    public int ID { get; set; }
    public int ReservedAgentID { get; set; }
    public string? ReservedAgentName { get; set; }
    public int ServiceGroupID { get; set; }
    public string? EmailAddress { get; set; }
}

public sealed class DispatchSMS
{
    public string? __type { get; set; }
    public int ID { get; set; }
    public int ReservedAgentID { get; set; }
    public string? ReservedAgentName { get; set; }
    public int ServiceGroupID { get; set; }
    public string? SMSAddress { get; set; }
}

public sealed class DispatchCampaignCall
{
    public string? __type { get; set; }
    public int ID { get; set; }
    public string? Name { get; set; }
    public string? Number { get; set; }
    public int CampaignID { get; set; }
    public int ServiceGroupID { get; set; }
    public int ReservedAgentID { get; set; }
    public string? ReservedAgentName { get; set; }
    public int PreferredAgentID { get; set; }
    public string? PreferredAgentName { get; set; }
    public CampaignCustomerField[] Fields { get; set; } = [];
}

public sealed class NotReadyReason
{
    public string? __type { get; set; }
    public int ID { get; set; }
    public string? Name { get; set; }
}

public sealed class CQCode
{
    public string? __type { get; set; }
    public int ID { get; set; }
    public string? Code { get; set; }
    public string? Name { get; set; }
}

public sealed class Tab
{
    public string? __type { get; set; }
    public int Index { get; set; }
    public string? Name { get; set; }
    public string? Symbol { get; set; }
    public bool Selected { get; set; }
    public bool InDockBar { get; set; }
    public bool Focused { get; set; }
}

public sealed class Template
{
    public string? __type { get; set; }
    public int ID { get; set; }
    public string? Name { get; set; }
}

public sealed class RealTimeInformation
{
    public string? __type { get; set; }
    public int ServiceGroupID { get; set; }
    public string? ServiceGroupName { get; set; }
    public int CallsInQueue { get; set; }
}

[JsonConverter(typeof(TolerantStringEnumConverter<UpdateType>))]
public enum UpdateType
{
    Add = 0,
    Update = 1,
    Delete = 2
}

[JsonConverter(typeof(TolerantStringEnumConverter<SessionState>))]
public enum SessionState
{
    Failed = -1,
    Undefined = 0,
    Idle = 1,
    Dialing = 2,
    Offered = 3,
    Calling = 4,
    Connected = 6,
    Held = 8,
    OnHold = 9,
    Conference = 10,
    Clearing = 11,
    Clerical = 99,
    ForceClearing = 100,
    EmailSmsOffered = 101,
    EmailSmsHandling = 102
}

[JsonConverter(typeof(TolerantStringEnumConverter<CallType>))]
public enum CallType
{
    Unknown = 0,
    Incoming = 1,
    Outgoing = 2,
    Consultation = 3,
    Callback = 4,
    AttendantRecall = 5
}

[JsonConverter(typeof(TolerantStringEnumConverter<CallRecordingState>))]
public enum CallRecordingState
{
    Stopped = 0,
    Paused = 1,
    Dialing = 2,
    Recording = 3,
    Unknown = 999
}

[JsonConverter(typeof(TolerantStringEnumConverter<MediaType>))]
public enum MediaType
{
    Undefined = 0,
    Chat = 1,
    Voice = 2,
    Email = 3,
    SMS = 4,
    OpenMedia = 5
}
