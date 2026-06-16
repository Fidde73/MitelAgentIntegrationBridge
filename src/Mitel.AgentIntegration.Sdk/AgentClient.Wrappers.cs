namespace Mitel.AgentIntegration.Sdk;

public sealed partial class AgentClient
{
    public Task<bool> InitializeAsync(CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("Initialize", cancellationToken);
    public Task<bool> UninitializeAsync(CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("Uninitialize", cancellationToken);
    public Task<bool> CanInitializeAsync(CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("CanInitialize", cancellationToken);
    public Task<bool> IsBSARunningAsync(CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("IsBSARunning", cancellationToken);
    public Task<bool> LaunchBSAAsync(CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("LaunchBSA", cancellationToken);
    public Task<bool> LaunchBSAWithCredentialsAsync(string logonId, string password, string? extension = null, string? oasServer = null, CancellationToken cancellationToken = default) =>
        InvokeRequiredBoolAsync("LaunchBSAWithCredentials", cancellationToken, logonId, password, extension, oasServer);
    public Task<bool> LaunchAgentWithParamsAsync(string logonId, string password, string? extension = null, string? oasServer = null, bool logon = true, CancellationToken cancellationToken = default) =>
        InvokeRequiredBoolAsync("LaunchAgentWithParams", cancellationToken, logonId, password, extension, oasServer, logon);
    public Task<UserInformation?> GetUserInformationAsync(CancellationToken cancellationToken = default) => InvokeAsync<UserInformation>("GetUserInformation", cancellationToken);
    public Task<bool> IsRegisteredAsync(CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("IsRegistered", cancellationToken);
    public Task CloseApplicationAsync(CancellationToken cancellationToken = default) => InvokeAsync<object>("CloseApplication", cancellationToken);

    public Task<bool> MakeCallAsync(string number, string name = "", bool useNumberTranslation = false, CancellationToken cancellationToken = default) =>
        InvokeRequiredBoolAsync("MakeCall", cancellationToken, number, name, useNumberTranslation);
    public Task<bool> AnswerActiveCallAsync(CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("AnswerActiveCall", cancellationToken);
    public Task<bool> AnswerCallAsync(int callId, CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("AnswerCall", cancellationToken, callId);
    public Task<bool> HangupActiveCallAsync(CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("HangupActiveCall", cancellationToken);
    public Task<bool> HangupCallAsync(int callId, CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("HangupCall", cancellationToken, callId);
    public Task<bool> HoldActiveCallAsync(CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("HoldActiveCall", cancellationToken);
    public Task<bool> RetrieveActiveCallAsync(CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("RetrieveActiveCall", cancellationToken);
    public Task<bool> RetrieveCallAsync(int callId, CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("RetrieveCall", cancellationToken, callId);
    public Task<bool> TransferCallAsync(int callId, CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("TransferCall", cancellationToken, callId);
    public Task<bool> ConferenceActiveCallAsync(CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("ConferenceActiveCall", cancellationToken);
    public Task<bool> EnterDtmfActiveCallAsync(string digits, CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("EnterDtmfActiveCall", cancellationToken, digits);
    public Task<bool> DeflectActiveCallAsync(string destination, CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("DeflectActiveCall", cancellationToken, destination);
    public Task<bool> DeflectCallAsync(int callId, string destination, CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("DeflectCall", cancellationToken, callId, destination);
    public Task<bool> ClearCurrentAuthenticatingCallAsync(CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("ClearCurrentAuthenticatingCall", cancellationToken);
    public Task<bool> ClearAuthenticatingCallAsync(int callId, CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("ClearAuthenticatingCall", cancellationToken, callId);
    public Task<bool> CanMakeCallAsync(CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("CanMakeCall", cancellationToken);
    public Task<bool> CanConferenceAsync(CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("CanConference", cancellationToken);
    public Task<bool> CanTransferAsync(CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("CanTransfer", cancellationToken);
    public Task<bool> SetPrivateDataAsync(int callId, string data, CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("SetPrivateData", cancellationToken, callId, data);
    public Task<bool> StartRecordingAsync(string agentId, bool allCalls, CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("StartRecording", cancellationToken, agentId, allCalls);
    public Task<bool> StopRecordingAsync(string agentId, bool allCalls, CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("StopRecording", cancellationToken, agentId, allCalls);
    public Task<bool> SetIVRDataAsync(int callId, string name, string data, CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("SetIVRData", cancellationToken, callId, name, data);
    public Task<bool> SetIVRDataWithCDRAsync(int callId, string name, string data, CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("SetIVRDataWithCDR", cancellationToken, callId, name, data);
    public Task<bool> IntrudeCallAsync(int callId, CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("IntrudeCall", cancellationToken, callId);
    public Task<bool> SetNameAsync(int callId, string name, CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("SetName", cancellationToken, callId, name);
    public Task<bool> CancelClericalAsync(int callId, CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("CancelClerical", cancellationToken, callId);
    public Task<bool> ExtendClericalAsync(int callId, CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("ExtendClerical", cancellationToken, callId);
    public Task<bool> RejectCallAsync(int callId, CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("RejectCall", cancellationToken, callId);

    public Task<bool> SetReadyStatusAsync(bool status, CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("SetReadyStatus", cancellationToken, status);
    public Task<bool> SetEmailReadyStatusAsync(bool status, CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("SetEmailReadyStatus", cancellationToken, status);
    public Task<bool> SetOpenMediaReadyStatusAsync(bool status, CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("SetOpenMediaReadyStatus", cancellationToken, status);
    public Task<bool> SetChatReadyStatusAsync(bool status, CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("SetChatReadyStatus", cancellationToken, status);
    public Task<bool> SetCampaignCallStatusAsync(int callId, int status, bool isSuccess, string? comment = null, CancellationToken cancellationToken = default) =>
        InvokeRequiredBoolAsync("SetCampaignCallStatus", cancellationToken, callId, status, isSuccess, comment);
    public Task<NotReadyReason[]?> GetNotReadyReasonsAsync(CancellationToken cancellationToken = default) => InvokeAsync<NotReadyReason[]>("GetNotReadyReasons", cancellationToken);
    public Task<bool> StartMonitorAsync(string agentLogonId, CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("StartMonitor", cancellationToken, agentLogonId);
    public Task<bool> StopMonitorAsync(CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("StopMonitor", cancellationToken);
    public Task<bool> EnterCQCodesAsync(int callId, CQCode[] cqCodes, CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("EnterCQCodes", cancellationToken, callId, cqCodes);
    public Task<CQCode[]?> GetCQCodesAsync(int serviceGroupId, CancellationToken cancellationToken = default) => InvokeAsync<CQCode[]>("GetCQCodes", cancellationToken, serviceGroupId);
    public Task<CQCode[]?> GetCallCQCodesAsync(int callId, CancellationToken cancellationToken = default) => InvokeAsync<CQCode[]>("GetCallCQCodes", cancellationToken, callId);

    public Task<Call[]?> GetCallsAsync(CancellationToken cancellationToken = default) => InvokeAsync<Call[]>("GetCalls", cancellationToken);
    public Task<Email[]?> GetEmailsAsync(CancellationToken cancellationToken = default) => InvokeAsync<Email[]>("GetEmails", cancellationToken);
    public Task<SMS[]?> GetSMSAsync(CancellationToken cancellationToken = default) => InvokeAsync<SMS[]>("GetSMS", cancellationToken);
    public Task<OpenMedia[]?> GetOpenMediaAsync(CancellationToken cancellationToken = default) => InvokeAsync<OpenMedia[]>("GetOpenMedia", cancellationToken);
    public Task<Chat[]?> GetChatsAsync(CancellationToken cancellationToken = default) => InvokeAsync<Chat[]>("GetChats", cancellationToken);

    public Task<bool> SubscribeDispatchPersonalCallsAsync(int serviceGroupId, bool subscribe, CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("SubscribeDispatchPersonalCalls", cancellationToken, serviceGroupId, subscribe);
    public Task<bool> SubscribeDispatchVoiceCallsAsync(int serviceGroupId, bool subscribe, CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("SubscribeDispatchVoiceCalls", cancellationToken, serviceGroupId, subscribe);
    public Task<bool> SubscribeDispatchEmailsAsync(int serviceGroupId, bool subscribe, CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("SubscribeDispatchEmails", cancellationToken, serviceGroupId, subscribe);
    public Task<bool> SubscribeDispatchSMSsAsync(int serviceGroupId, bool subscribe, CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("SubscribeDispatchSMSs", cancellationToken, serviceGroupId, subscribe);
    public Task<bool> SubscribeDispatchCampaignCallsAsync(int campaignId, bool subscribe, CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("SubscribeDispatchCampaignCalls", cancellationToken, campaignId, subscribe);
    public Task<bool> RetrieveDispatchPersonalCallAsync(int callId, CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("RetrieveDispatchPersonalCall", cancellationToken, callId);
    public Task<bool> RetrieveDispatchVoiceCallAsync(int callId, CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("RetrieveDispatchVoiceCall", cancellationToken, callId);
    public Task<bool> RetrieveDispatchEmailAsync(int callId, CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("RetrieveDispatchEmail", cancellationToken, callId);
    public Task<bool> RetrieveDispatchSMSAsync(int callId, CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("RetrieveDispatchSMS", cancellationToken, callId);
    public Task<bool> RetrieveDispatchCampaignCallAsync(int customerId, bool reserve, CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("RetrieveDispatchCampaignCall", cancellationToken, customerId, reserve);
    public Task<bool> EnableDispatchEventsAsync(bool enable, CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("EnableDispatchEvents", cancellationToken, enable);

    public Task<bool> SetTabHeaderSymbolAsync(int tabIndex, string symbol, CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("SetTabHeaderSymbol", cancellationToken, tabIndex, symbol);
    public Task<bool> SelectTabAsync(int tabIndex, CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("SelectTab", cancellationToken, tabIndex);
    public Task<Tab[]?> GetAllTabsAsync(CancellationToken cancellationToken = default) => InvokeAsync<Tab[]>("GetAllTabs", cancellationToken);
    public Task<Tab?> GetTabByNameAsync(string name, CancellationToken cancellationToken = default) => InvokeAsync<Tab>("GetTabByName", cancellationToken, name);
    public Task<Tab?> GetTabAsync(CancellationToken cancellationToken = default) => InvokeAsync<Tab>("GetTab", cancellationToken);
    public Task<bool> TabReloadAsync(int tabIndex, CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("TabReload", cancellationToken, tabIndex);
    public Task<bool> TabNavigateAsync(int tabIndex, string url, CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("TabNavigate", cancellationToken, tabIndex, url);
    public Task<bool> SubscribeRealTimeInformationAsync(int serviceGroupId, bool subscribe, CancellationToken cancellationToken = default) => InvokeRequiredBoolAsync("SubscribeRealTimeInformation", cancellationToken, serviceGroupId, subscribe);

    public Task<bool> SendEmailAsync(string to, string cc, string bcc, string subject, string body, int serviceGroupId, CancellationToken cancellationToken = default) =>
        InvokeRequiredBoolAsync("SendEmail", cancellationToken, to, cc, bcc, subject, body, serviceGroupId);
    public Task<bool> SendAttendantEmailAsync(string to, string cc, string bcc, string subject, string body, int serviceGroupId, CancellationToken cancellationToken = default) =>
        InvokeRequiredBoolAsync("SendAttendantEmail", cancellationToken, to, cc, bcc, subject, body, serviceGroupId);
    public Task<Template[]?> GetEmailTemplatesAsync(CancellationToken cancellationToken = default) => InvokeAsync<Template[]>("GetEmailTemplates", cancellationToken);
    public Task<Template[]?> GetSMSTemplatesAsync(CancellationToken cancellationToken = default) => InvokeAsync<Template[]>("GetSMSTemplates", cancellationToken);
    public Task<bool> SendSMSAsync(string to, string message, int serviceGroupId, CancellationToken cancellationToken = default) =>
        InvokeRequiredBoolAsync("SendSMS", cancellationToken, to, message, serviceGroupId);

    private async Task<bool> InvokeRequiredBoolAsync(string method, CancellationToken cancellationToken, params object?[] args)
    {
        return await InvokeAsync<bool>(method, cancellationToken, args).ConfigureAwait(false);
    }
}
