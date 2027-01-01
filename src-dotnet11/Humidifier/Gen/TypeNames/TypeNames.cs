namespace Humidifier;
public class AWS
{
    public class ACMPCA
    {
        public const string Certificate = "AWS::ACMPCA::Certificate";
        public const string CertificateAuthority = "AWS::ACMPCA::CertificateAuthority";
        public const string CertificateAuthorityActivation = "AWS::ACMPCA::CertificateAuthorityActivation";
        public const string Permission = "AWS::ACMPCA::Permission";
    }
    public class AIOps
    {
        public const string InvestigationGroup = "AWS::AIOps::InvestigationGroup";
    }
    public class APIPortal
    {
        public const string DiscoveryConfiguration = "AWS::APIPortal::DiscoveryConfiguration";
        public const string DiscoveryEnablement = "AWS::APIPortal::DiscoveryEnablement";
        public const string ManagedApi = "AWS::APIPortal::ManagedApi";
        public const string OrganizationDiscoveryConfiguration = "AWS::APIPortal::OrganizationDiscoveryConfiguration";
        public const string Portal = "AWS::APIPortal::Portal";
        public const string PortalPublication = "AWS::APIPortal::PortalPublication";
        public const string Product = "AWS::APIPortal::Product";
        public const string ProductApiPage = "AWS::APIPortal::ProductApiPage";
        public const string ProductDisplayOrder = "AWS::APIPortal::ProductDisplayOrder";
        public const string ProductManagedApiAssociation = "AWS::APIPortal::ProductManagedApiAssociation";
        public const string ProductPage = "AWS::APIPortal::ProductPage";
        public const string ProductSharingPolicy = "AWS::APIPortal::ProductSharingPolicy";
    }
    public class APS
    {
        public const string AnomalyDetector = "AWS::APS::AnomalyDetector";
        public const string ResourcePolicy = "AWS::APS::ResourcePolicy";
        public const string RuleGroupsNamespace = "AWS::APS::RuleGroupsNamespace";
        public const string Scraper = "AWS::APS::Scraper";
        public const string Workspace = "AWS::APS::Workspace";
    }
    public class ARCRegionSwitch
    {
        public const string Plan = "AWS::ARCRegionSwitch::Plan";
    }
    public class ARCZonalShift
    {
        public const string AutoshiftObserverNotificationStatus = "AWS::ARCZonalShift::AutoshiftObserverNotificationStatus";
        public const string ZonalAutoshiftConfiguration = "AWS::ARCZonalShift::ZonalAutoshiftConfiguration";
    }
    public class AWSExternalAnthropic
    {
        public const string Workspace = "AWS::AWSExternalAnthropic::Workspace";
    }
    public class AccessAnalyzer
    {
        public const string Analyzer = "AWS::AccessAnalyzer::Analyzer";
        public const string ArchiveRule = "AWS::AccessAnalyzer::ArchiveRule";
    }
    public class AccountAccess
    {
        public const string Application = "AWS::AccountAccess::Application";
        public const string Entitlement = "AWS::AccountAccess::Entitlement";
    }
    public class AgentRegistry
    {
        public const string Publisher = "AWS::AgentRegistry::Publisher";
        public const string Registry = "AWS::AgentRegistry::Registry";
        public const string RegistryRecord = "AWS::AgentRegistry::RegistryRecord";
    }
    public class AmazonMQ
    {
        public const string Broker = "AWS::AmazonMQ::Broker";
        public const string Configuration = "AWS::AmazonMQ::Configuration";
        public const string ConfigurationAssociation = "AWS::AmazonMQ::ConfigurationAssociation";
    }
    public class Amplify
    {
        public const string App = "AWS::Amplify::App";
        public const string Branch = "AWS::Amplify::Branch";
        public const string Domain = "AWS::Amplify::Domain";
        public const string Jobs = "AWS::Amplify::Jobs";
        public const string Webhook = "AWS::Amplify::Webhook";
    }
    public class AmplifyGen3
    {
        public const string Alias = "AWS::AmplifyGen3::Alias";
        public const string App = "AWS::AmplifyGen3::App";
        public const string Branch = "AWS::AmplifyGen3::Branch";
        public const string Deployment = "AWS::AmplifyGen3::Deployment";
        public const string DomainAssociation = "AWS::AmplifyGen3::DomainAssociation";
        public const string Environment = "AWS::AmplifyGen3::Environment";
        public const string IntegrationConfiguration = "AWS::AmplifyGen3::IntegrationConfiguration";
        public const string IntegrationConnection = "AWS::AmplifyGen3::IntegrationConnection";
        public const string NetworkConnector = "AWS::AmplifyGen3::NetworkConnector";
    }
    public class AmplifyUIBuilder
    {
        public const string CodegenJob = "AWS::AmplifyUIBuilder::CodegenJob";
        public const string Component = "AWS::AmplifyUIBuilder::Component";
        public const string Form = "AWS::AmplifyUIBuilder::Form";
        public const string Theme = "AWS::AmplifyUIBuilder::Theme";
    }
    public class ApiGateway
    {
        public const string Account = "AWS::ApiGateway::Account";
        public const string ApiKey = "AWS::ApiGateway::ApiKey";
        public const string Authorizer = "AWS::ApiGateway::Authorizer";
        public const string BasePathMapping = "AWS::ApiGateway::BasePathMapping";
        public const string BasePathMappingV2 = "AWS::ApiGateway::BasePathMappingV2";
        public const string ClientCertificate = "AWS::ApiGateway::ClientCertificate";
        public const string Deployment = "AWS::ApiGateway::Deployment";
        public const string DocumentationPart = "AWS::ApiGateway::DocumentationPart";
        public const string DocumentationVersion = "AWS::ApiGateway::DocumentationVersion";
        public const string DomainName = "AWS::ApiGateway::DomainName";
        public const string DomainNameAccessAssociation = "AWS::ApiGateway::DomainNameAccessAssociation";
        public const string DomainNameV2 = "AWS::ApiGateway::DomainNameV2";
        public const string GatewayResponse = "AWS::ApiGateway::GatewayResponse";
        public const string Method = "AWS::ApiGateway::Method";
        public const string Model = "AWS::ApiGateway::Model";
        public const string RequestValidator = "AWS::ApiGateway::RequestValidator";
        public const string Resource = "AWS::ApiGateway::Resource";
        public const string RestApi = "AWS::ApiGateway::RestApi";
        public const string Stage = "AWS::ApiGateway::Stage";
        public const string UsagePlan = "AWS::ApiGateway::UsagePlan";
        public const string UsagePlanKey = "AWS::ApiGateway::UsagePlanKey";
        public const string VpcLink = "AWS::ApiGateway::VpcLink";
    }
    public class ApiGatewayV2
    {
        public const string Api = "AWS::ApiGatewayV2::Api";
        public const string ApiGatewayManagedOverrides = "AWS::ApiGatewayV2::ApiGatewayManagedOverrides";
        public const string ApiMapping = "AWS::ApiGatewayV2::ApiMapping";
        public const string Authorizer = "AWS::ApiGatewayV2::Authorizer";
        public const string Deployment = "AWS::ApiGatewayV2::Deployment";
        public const string DomainName = "AWS::ApiGatewayV2::DomainName";
        public const string Integration = "AWS::ApiGatewayV2::Integration";
        public const string IntegrationResponse = "AWS::ApiGatewayV2::IntegrationResponse";
        public const string Model = "AWS::ApiGatewayV2::Model";
        public const string PortalProduct = "AWS::ApiGatewayV2::PortalProduct";
        public const string Route = "AWS::ApiGatewayV2::Route";
        public const string RouteResponse = "AWS::ApiGatewayV2::RouteResponse";
        public const string RoutingRule = "AWS::ApiGatewayV2::RoutingRule";
        public const string Stage = "AWS::ApiGatewayV2::Stage";
        public const string VpcLink = "AWS::ApiGatewayV2::VpcLink";
    }
    public class AppConfig
    {
        public const string Application = "AWS::AppConfig::Application";
        public const string ConfigurationProfile = "AWS::AppConfig::ConfigurationProfile";
        public const string Deployment = "AWS::AppConfig::Deployment";
        public const string DeploymentStrategy = "AWS::AppConfig::DeploymentStrategy";
        public const string Environment = "AWS::AppConfig::Environment";
        public const string ExperimentDefinition = "AWS::AppConfig::ExperimentDefinition";
        public const string ExperimentRun = "AWS::AppConfig::ExperimentRun";
        public const string Extension = "AWS::AppConfig::Extension";
        public const string ExtensionAssociation = "AWS::AppConfig::ExtensionAssociation";
        public const string HostedConfigurationVersion = "AWS::AppConfig::HostedConfigurationVersion";
    }
    public class AppFabric
    {
        public const string AppAuthorization = "AWS::AppFabric::AppAuthorization";
        public const string AppBundle = "AWS::AppFabric::AppBundle";
        public const string Ingestion = "AWS::AppFabric::Ingestion";
        public const string IngestionDestination = "AWS::AppFabric::IngestionDestination";
    }
    public class AppFlow
    {
        public const string Connector = "AWS::AppFlow::Connector";
        public const string ConnectorProfile = "AWS::AppFlow::ConnectorProfile";
        public const string Flow = "AWS::AppFlow::Flow";
    }
    public class AppIntegrations
    {
        public const string Application = "AWS::AppIntegrations::Application";
        public const string DataIntegration = "AWS::AppIntegrations::DataIntegration";
        public const string EventIntegration = "AWS::AppIntegrations::EventIntegration";
    }
    public class AppMesh
    {
        public const string GatewayRoute = "AWS::AppMesh::GatewayRoute";
        public const string Mesh = "AWS::AppMesh::Mesh";
        public const string Route = "AWS::AppMesh::Route";
        public const string VirtualGateway = "AWS::AppMesh::VirtualGateway";
        public const string VirtualNode = "AWS::AppMesh::VirtualNode";
        public const string VirtualRouter = "AWS::AppMesh::VirtualRouter";
        public const string VirtualService = "AWS::AppMesh::VirtualService";
    }
    public class AppRunner
    {
        public const string AutoScalingConfiguration = "AWS::AppRunner::AutoScalingConfiguration";
        public const string ObservabilityConfiguration = "AWS::AppRunner::ObservabilityConfiguration";
        public const string Service = "AWS::AppRunner::Service";
        public const string VpcConnector = "AWS::AppRunner::VpcConnector";
        public const string VpcIngressConnection = "AWS::AppRunner::VpcIngressConnection";
    }
    public class AppStream
    {
        public const string AppBlock = "AWS::AppStream::AppBlock";
        public const string AppBlockBuilder = "AWS::AppStream::AppBlockBuilder";
        public const string Application = "AWS::AppStream::Application";
        public const string ApplicationEntitlementAssociation = "AWS::AppStream::ApplicationEntitlementAssociation";
        public const string ApplicationFleetAssociation = "AWS::AppStream::ApplicationFleetAssociation";
        public const string DirectoryConfig = "AWS::AppStream::DirectoryConfig";
        public const string Entitlement = "AWS::AppStream::Entitlement";
        public const string Fleet = "AWS::AppStream::Fleet";
        public const string Image = "AWS::AppStream::Image";
        public const string ImageBuilder = "AWS::AppStream::ImageBuilder";
        public const string Stack = "AWS::AppStream::Stack";
        public const string StackFleetAssociation = "AWS::AppStream::StackFleetAssociation";
        public const string StackUserAssociation = "AWS::AppStream::StackUserAssociation";
        public const string User = "AWS::AppStream::User";
    }
    public class AppSync
    {
        public const string Api = "AWS::AppSync::Api";
        public const string ApiCache = "AWS::AppSync::ApiCache";
        public const string ApiKey = "AWS::AppSync::ApiKey";
        public const string ChannelNamespace = "AWS::AppSync::ChannelNamespace";
        public const string DataSource = "AWS::AppSync::DataSource";
        public const string DomainName = "AWS::AppSync::DomainName";
        public const string DomainNameApiAssociation = "AWS::AppSync::DomainNameApiAssociation";
        public const string FunctionConfiguration = "AWS::AppSync::FunctionConfiguration";
        public const string GraphQLApi = "AWS::AppSync::GraphQLApi";
        public const string GraphQLSchema = "AWS::AppSync::GraphQLSchema";
        public const string Resolver = "AWS::AppSync::Resolver";
        public const string SourceApiAssociation = "AWS::AppSync::SourceApiAssociation";
        public const string Type = "AWS::AppSync::Type";
    }
    public class AppTest
    {
        public const string TestCase = "AWS::AppTest::TestCase";
    }
    public class ApplicationAutoScaling
    {
        public const string ScalableTarget = "AWS::ApplicationAutoScaling::ScalableTarget";
        public const string ScalingPolicy = "AWS::ApplicationAutoScaling::ScalingPolicy";
    }
    public class ApplicationInsights
    {
        public const string Application = "AWS::ApplicationInsights::Application";
    }
    public class ApplicationSignals
    {
        public const string Discovery = "AWS::ApplicationSignals::Discovery";
        public const string GroupingConfiguration = "AWS::ApplicationSignals::GroupingConfiguration";
        public const string InstrumentationConfig = "AWS::ApplicationSignals::InstrumentationConfig";
        public const string ServiceLevelObjective = "AWS::ApplicationSignals::ServiceLevelObjective";
    }
    public class Assurance
    {
        public const string Environment = "AWS::Assurance::Environment";
    }
    public class Athena
    {
        public const string CapacityReservation = "AWS::Athena::CapacityReservation";
        public const string DataCatalog = "AWS::Athena::DataCatalog";
        public const string NamedQuery = "AWS::Athena::NamedQuery";
        public const string PreparedStatement = "AWS::Athena::PreparedStatement";
        public const string Session = "AWS::Athena::Session";
        public const string SystemTables = "AWS::Athena::SystemTables";
        public const string WorkGroup = "AWS::Athena::WorkGroup";
    }
    public class AuditManager
    {
        public const string Assessment = "AWS::AuditManager::Assessment";
    }
    public class AutoScaling
    {
        public const string AutoScalingGroup = "AWS::AutoScaling::AutoScalingGroup";
        public const string LaunchConfiguration = "AWS::AutoScaling::LaunchConfiguration";
        public const string LifecycleHook = "AWS::AutoScaling::LifecycleHook";
        public const string ScalingPolicy = "AWS::AutoScaling::ScalingPolicy";
        public const string ScheduledAction = "AWS::AutoScaling::ScheduledAction";
        public const string WarmPool = "AWS::AutoScaling::WarmPool";
    }
    public class AutoScalingPlans
    {
        public const string ScalingPlan = "AWS::AutoScalingPlans::ScalingPlan";
    }
    public class B2BI
    {
        public const string Capability = "AWS::B2BI::Capability";
        public const string Partnership = "AWS::B2BI::Partnership";
        public const string Profile = "AWS::B2BI::Profile";
        public const string Transformer = "AWS::B2BI::Transformer";
    }
    public class BCM
    {
        public const string Dashboard = "AWS::BCM::Dashboard";
        public const string ScheduledReport = "AWS::BCM::ScheduledReport";
    }
    public class BCMDataExports
    {
        public const string Export = "AWS::BCMDataExports::Export";
        public const string Table = "AWS::BCMDataExports::Table";
    }
    public class Backup
    {
        public const string BackupAccessPoint = "AWS::Backup::BackupAccessPoint";
        public const string BackupPlan = "AWS::Backup::BackupPlan";
        public const string BackupSelection = "AWS::Backup::BackupSelection";
        public const string BackupVault = "AWS::Backup::BackupVault";
        public const string Framework = "AWS::Backup::Framework";
        public const string LegalHold = "AWS::Backup::LegalHold";
        public const string LogicallyAirGappedBackupVault = "AWS::Backup::LogicallyAirGappedBackupVault";
        public const string ManagedRecoveryPoint = "AWS::Backup::ManagedRecoveryPoint";
        public const string RecoveryPoint = "AWS::Backup::RecoveryPoint";
        public const string ReportPlan = "AWS::Backup::ReportPlan";
        public const string RestoreTestingPlan = "AWS::Backup::RestoreTestingPlan";
        public const string RestoreTestingSelection = "AWS::Backup::RestoreTestingSelection";
        public const string TieringConfiguration = "AWS::Backup::TieringConfiguration";
    }
    public class BackupExternal
    {
        public const string Appliance = "AWS::BackupExternal::Appliance";
        public const string ApplianceNode = "AWS::BackupExternal::ApplianceNode";
        public const string ResourceProvider = "AWS::BackupExternal::ResourceProvider";
        public const string ResourceTarget = "AWS::BackupExternal::ResourceTarget";
    }
    public class BackupGateway
    {
        public const string Gateway = "AWS::BackupGateway::Gateway";
        public const string Hypervisor = "AWS::BackupGateway::Hypervisor";
        public const string VirtualMachine = "AWS::BackupGateway::VirtualMachine";
    }
    public class BackupSearch
    {
        public const string SearchJob = "AWS::BackupSearch::SearchJob";
        public const string SearchResultExportJob = "AWS::BackupSearch::SearchResultExportJob";
    }
    public class Batch
    {
        public const string ComputeEnvironment = "AWS::Batch::ComputeEnvironment";
        public const string ConsumableResource = "AWS::Batch::ConsumableResource";
        public const string JobDefinition = "AWS::Batch::JobDefinition";
        public const string JobQueue = "AWS::Batch::JobQueue";
        public const string QuotaShare = "AWS::Batch::QuotaShare";
        public const string SchedulingPolicy = "AWS::Batch::SchedulingPolicy";
        public const string ServiceEnvironment = "AWS::Batch::ServiceEnvironment";
    }
    public class BcmPricingCalculator
    {
        public const string BillEstimate = "AWS::BcmPricingCalculator::BillEstimate";
        public const string BillScenario = "AWS::BcmPricingCalculator::BillScenario";
        public const string WorkloadEstimate = "AWS::BcmPricingCalculator::WorkloadEstimate";
    }
    public class Bedrock
    {
        public const string Agent = "AWS::Bedrock::Agent";
        public const string AgentAlias = "AWS::Bedrock::AgentAlias";
        public const string ApplicationInferenceProfile = "AWS::Bedrock::ApplicationInferenceProfile";
        public const string AsyncInvoke = "AWS::Bedrock::AsyncInvoke";
        public const string AutomatedReasoningPolicy = "AWS::Bedrock::AutomatedReasoningPolicy";
        public const string AutomatedReasoningPolicyVersion = "AWS::Bedrock::AutomatedReasoningPolicyVersion";
        public const string Blueprint = "AWS::Bedrock::Blueprint";
        public const string DataAutomationLibrary = "AWS::Bedrock::DataAutomationLibrary";
        public const string DataAutomationLibraryIngestionJob = "AWS::Bedrock::DataAutomationLibraryIngestionJob";
        public const string DataAutomationProject = "AWS::Bedrock::DataAutomationProject";
        public const string DataSource = "AWS::Bedrock::DataSource";
        public const string DefaultPromptRouter = "AWS::Bedrock::DefaultPromptRouter";
        public const string EnforcedGuardrailConfiguration = "AWS::Bedrock::EnforcedGuardrailConfiguration";
        public const string EvaluationJob = "AWS::Bedrock::EvaluationJob";
        public const string Flow = "AWS::Bedrock::Flow";
        public const string FlowAlias = "AWS::Bedrock::FlowAlias";
        public const string FlowExecution = "AWS::Bedrock::FlowExecution";
        public const string FlowVersion = "AWS::Bedrock::FlowVersion";
        public const string FoundationModel = "AWS::Bedrock::FoundationModel";
        public const string Guardrail = "AWS::Bedrock::Guardrail";
        public const string GuardrailVersion = "AWS::Bedrock::GuardrailVersion";
        public const string ImportedModel = "AWS::Bedrock::ImportedModel";
        public const string IntelligentPromptRouter = "AWS::Bedrock::IntelligentPromptRouter";
        public const string KnowledgeBase = "AWS::Bedrock::KnowledgeBase";
        public const string KnowledgeBasePolicy = "AWS::Bedrock::KnowledgeBasePolicy";
        public const string ModelImportJob = "AWS::Bedrock::ModelImportJob";
        public const string ModelInvocationJob = "AWS::Bedrock::ModelInvocationJob";
        public const string Prompt = "AWS::Bedrock::Prompt";
        public const string PromptVersion = "AWS::Bedrock::PromptVersion";
        public const string ResourcePolicy = "AWS::Bedrock::ResourcePolicy";
        public const string RetrievalInstruction = "AWS::Bedrock::RetrievalInstruction";
        public const string Session = "AWS::Bedrock::Session";
    }
    public class BedrockAgentCore
    {
        public const string ApiKeyCredentialProvider = "AWS::BedrockAgentCore::ApiKeyCredentialProvider";
        public const string Browser = "AWS::BedrockAgentCore::Browser";
        public const string BrowserCustom = "AWS::BedrockAgentCore::BrowserCustom";
        public const string BrowserProfile = "AWS::BedrockAgentCore::BrowserProfile";
        public const string CapacityProvider = "AWS::BedrockAgentCore::CapacityProvider";
        public const string CodeInterpreter = "AWS::BedrockAgentCore::CodeInterpreter";
        public const string CodeInterpreterCustom = "AWS::BedrockAgentCore::CodeInterpreterCustom";
        public const string ConfigurationBundle = "AWS::BedrockAgentCore::ConfigurationBundle";
        public const string ConfigurationBundleVersion = "AWS::BedrockAgentCore::ConfigurationBundleVersion";
        public const string ConsentPortal = "AWS::BedrockAgentCore::ConsentPortal";
        public const string Dataset = "AWS::BedrockAgentCore::Dataset";
        public const string Evaluator = "AWS::BedrockAgentCore::Evaluator";
        public const string Gateway = "AWS::BedrockAgentCore::Gateway";
        public const string GatewayRateLimit = "AWS::BedrockAgentCore::GatewayRateLimit";
        public const string GatewayRule = "AWS::BedrockAgentCore::GatewayRule";
        public const string GatewayTarget = "AWS::BedrockAgentCore::GatewayTarget";
        public const string Harness = "AWS::BedrockAgentCore::Harness";
        public const string HarnessEndpoint = "AWS::BedrockAgentCore::HarnessEndpoint";
        public const string HarnessVersion = "AWS::BedrockAgentCore::HarnessVersion";
        public const string Memory = "AWS::BedrockAgentCore::Memory";
        public const string OAuth2CredentialProvider = "AWS::BedrockAgentCore::OAuth2CredentialProvider";
        public const string OnlineEvaluationConfig = "AWS::BedrockAgentCore::OnlineEvaluationConfig";
        public const string PaymentConnector = "AWS::BedrockAgentCore::PaymentConnector";
        public const string PaymentCredentialProvider = "AWS::BedrockAgentCore::PaymentCredentialProvider";
        public const string PaymentManager = "AWS::BedrockAgentCore::PaymentManager";
        public const string Policy = "AWS::BedrockAgentCore::Policy";
        public const string PolicyEngine = "AWS::BedrockAgentCore::PolicyEngine";
        public const string PolicyGeneration = "AWS::BedrockAgentCore::PolicyGeneration";
        public const string ResourcePolicy = "AWS::BedrockAgentCore::ResourcePolicy";
        public const string Runtime = "AWS::BedrockAgentCore::Runtime";
        public const string RuntimeEndpoint = "AWS::BedrockAgentCore::RuntimeEndpoint";
        public const string TokenVault = "AWS::BedrockAgentCore::TokenVault";
        public const string WorkloadIdentity = "AWS::BedrockAgentCore::WorkloadIdentity";
    }
    public class BedrockMantle
    {
        public const string Project = "AWS::BedrockMantle::Project";
    }
    public class Billing
    {
        public const string BillingView = "AWS::Billing::BillingView";
    }
    public class BillingConductor
    {
        public const string BillingGroup = "AWS::BillingConductor::BillingGroup";
        public const string CustomLineItem = "AWS::BillingConductor::CustomLineItem";
        public const string PricingPlan = "AWS::BillingConductor::PricingPlan";
        public const string PricingRule = "AWS::BillingConductor::PricingRule";
    }
    public class Braket
    {
        public const string Job = "AWS::Braket::Job";
        public const string QuantumTask = "AWS::Braket::QuantumTask";
        public const string SpendingLimit = "AWS::Braket::SpendingLimit";
    }
    public class Budgets
    {
        public const string Budget = "AWS::Budgets::Budget";
        public const string BudgetsAction = "AWS::Budgets::BudgetsAction";
    }
    public class CE
    {
        public const string AnomalyMonitor = "AWS::CE::AnomalyMonitor";
        public const string AnomalySubscription = "AWS::CE::AnomalySubscription";
        public const string CostCategory = "AWS::CE::CostCategory";
    }
    public class CUR
    {
        public const string ReportDefinition = "AWS::CUR::ReportDefinition";
    }
    public class Cases
    {
        public const string Case = "AWS::Cases::Case";
        public const string CaseRule = "AWS::Cases::CaseRule";
        public const string Domain = "AWS::Cases::Domain";
        public const string Field = "AWS::Cases::Field";
        public const string Layout = "AWS::Cases::Layout";
        public const string RelatedItem = "AWS::Cases::RelatedItem";
        public const string Template = "AWS::Cases::Template";
    }
    public class Cassandra
    {
        public const string Keyspace = "AWS::Cassandra::Keyspace";
        public const string Stream = "AWS::Cassandra::Stream";
        public const string Table = "AWS::Cassandra::Table";
        public const string Type = "AWS::Cassandra::Type";
    }
    public class CertificateManager
    {
        public const string Account = "AWS::CertificateManager::Account";
        public const string AcmeDomainValidation = "AWS::CertificateManager::AcmeDomainValidation";
        public const string AcmeEndpoint = "AWS::CertificateManager::AcmeEndpoint";
        public const string AcmeExternalAccountBinding = "AWS::CertificateManager::AcmeExternalAccountBinding";
        public const string Certificate = "AWS::CertificateManager::Certificate";
    }
    public class Chatbot
    {
        public const string CustomAction = "AWS::Chatbot::CustomAction";
        public const string MicrosoftTeamsChannelConfiguration = "AWS::Chatbot::MicrosoftTeamsChannelConfiguration";
        public const string SlackChannelConfiguration = "AWS::Chatbot::SlackChannelConfiguration";
    }
    public class Chime
    {
        public const string AppInstance = "AWS::Chime::AppInstance";
        public const string AppInstanceBot = "AWS::Chime::AppInstanceBot";
        public const string AppInstanceUser = "AWS::Chime::AppInstanceUser";
        public const string Channel = "AWS::Chime::Channel";
        public const string ChannelFlow = "AWS::Chime::ChannelFlow";
        public const string MediaCapturePipeline = "AWS::Chime::MediaCapturePipeline";
        public const string MediaConcatenationPipeline = "AWS::Chime::MediaConcatenationPipeline";
        public const string MediaInsightsPipeline = "AWS::Chime::MediaInsightsPipeline";
        public const string MediaInsightsPipelineConfiguration = "AWS::Chime::MediaInsightsPipelineConfiguration";
        public const string MediaLiveConnectorPipeline = "AWS::Chime::MediaLiveConnectorPipeline";
        public const string MediaPipelineKinesisVideoStreamPool = "AWS::Chime::MediaPipelineKinesisVideoStreamPool";
        public const string MediaStreamPipeline = "AWS::Chime::MediaStreamPipeline";
        public const string SipMediaApplication = "AWS::Chime::SipMediaApplication";
        public const string VoiceConnector = "AWS::Chime::VoiceConnector";
    }
    public class CleanRooms
    {
        public const string AnalysisTemplate = "AWS::CleanRooms::AnalysisTemplate";
        public const string Collaboration = "AWS::CleanRooms::Collaboration";
        public const string ConfiguredAudienceModelAssociation = "AWS::CleanRooms::ConfiguredAudienceModelAssociation";
        public const string ConfiguredTable = "AWS::CleanRooms::ConfiguredTable";
        public const string ConfiguredTableAssociation = "AWS::CleanRooms::ConfiguredTableAssociation";
        public const string IdMappingTable = "AWS::CleanRooms::IdMappingTable";
        public const string IdNamespaceAssociation = "AWS::CleanRooms::IdNamespaceAssociation";
        public const string IntermediateTable = "AWS::CleanRooms::IntermediateTable";
        public const string Membership = "AWS::CleanRooms::Membership";
        public const string PrivacyBudgetTemplate = "AWS::CleanRooms::PrivacyBudgetTemplate";
    }
    public class CleanRoomsML
    {
        public const string AudienceGenerationJob = "AWS::CleanRoomsML::AudienceGenerationJob";
        public const string AudienceModel = "AWS::CleanRoomsML::AudienceModel";
        public const string ConfiguredAudienceModel = "AWS::CleanRoomsML::ConfiguredAudienceModel";
        public const string ConfiguredModelAlgorithm = "AWS::CleanRoomsML::ConfiguredModelAlgorithm";
        public const string ConfiguredModelAlgorithmAssociation = "AWS::CleanRoomsML::ConfiguredModelAlgorithmAssociation";
        public const string MLInputChannel = "AWS::CleanRoomsML::MLInputChannel";
        public const string TrainedModel = "AWS::CleanRoomsML::TrainedModel";
        public const string TrainedModelInferenceJob = "AWS::CleanRoomsML::TrainedModelInferenceJob";
        public const string TrainingDataset = "AWS::CleanRoomsML::TrainingDataset";
    }
    public class Cloud9
    {
        public const string EnvironmentEC2 = "AWS::Cloud9::EnvironmentEC2";
    }
    public class CloudExtensions
    {
        public const string Profile = "AWS::CloudExtensions::Profile";
        public const string ProfileEntry = "AWS::CloudExtensions::ProfileEntry";
    }
    public class CloudFormation
    {
        public const string ChangeSet = "AWS::CloudFormation::ChangeSet";
        public const string CustomResource = "AWS::CloudFormation::CustomResource";
        public const string GeneratedTemplate = "AWS::CloudFormation::GeneratedTemplate";
        public const string GuardHook = "AWS::CloudFormation::GuardHook";
        public const string HookDefaultVersion = "AWS::CloudFormation::HookDefaultVersion";
        public const string HookTypeConfig = "AWS::CloudFormation::HookTypeConfig";
        public const string HookVersion = "AWS::CloudFormation::HookVersion";
        public const string LambdaHook = "AWS::CloudFormation::LambdaHook";
        public const string Macro = "AWS::CloudFormation::Macro";
        public const string ModuleDefaultVersion = "AWS::CloudFormation::ModuleDefaultVersion";
        public const string ModuleVersion = "AWS::CloudFormation::ModuleVersion";
        public const string PublicTypeVersion = "AWS::CloudFormation::PublicTypeVersion";
        public const string Publisher = "AWS::CloudFormation::Publisher";
        public const string ResourceDefaultVersion = "AWS::CloudFormation::ResourceDefaultVersion";
        public const string ResourceScan = "AWS::CloudFormation::ResourceScan";
        public const string ResourceVersion = "AWS::CloudFormation::ResourceVersion";
        public const string Stack = "AWS::CloudFormation::Stack";
        public const string StackSet = "AWS::CloudFormation::StackSet";
        public const string TypeActivation = "AWS::CloudFormation::TypeActivation";
        public const string TypePolicy = "AWS::CloudFormation::TypePolicy";
        public const string WaitCondition = "AWS::CloudFormation::WaitCondition";
        public const string WaitConditionHandle = "AWS::CloudFormation::WaitConditionHandle";
    }
    public class CloudFront
    {
        public const string AnycastIpList = "AWS::CloudFront::AnycastIpList";
        public const string CachePolicy = "AWS::CloudFront::CachePolicy";
        public const string CloudFrontOriginAccessIdentity = "AWS::CloudFront::CloudFrontOriginAccessIdentity";
        public const string ConnectionFunction = "AWS::CloudFront::ConnectionFunction";
        public const string ConnectionGroup = "AWS::CloudFront::ConnectionGroup";
        public const string ContinuousDeploymentPolicy = "AWS::CloudFront::ContinuousDeploymentPolicy";
        public const string Distribution = "AWS::CloudFront::Distribution";
        public const string DistributionTenant = "AWS::CloudFront::DistributionTenant";
        public const string FieldLevelEncryptionConfig = "AWS::CloudFront::FieldLevelEncryptionConfig";
        public const string FieldLevelEncryptionProfile = "AWS::CloudFront::FieldLevelEncryptionProfile";
        public const string Function = "AWS::CloudFront::Function";
        public const string KeyGroup = "AWS::CloudFront::KeyGroup";
        public const string KeyValueStore = "AWS::CloudFront::KeyValueStore";
        public const string MonitoringSubscription = "AWS::CloudFront::MonitoringSubscription";
        public const string OriginAccessControl = "AWS::CloudFront::OriginAccessControl";
        public const string OriginRequestPolicy = "AWS::CloudFront::OriginRequestPolicy";
        public const string PublicKey = "AWS::CloudFront::PublicKey";
        public const string RealtimeLogConfig = "AWS::CloudFront::RealtimeLogConfig";
        public const string ResponseHeadersPolicy = "AWS::CloudFront::ResponseHeadersPolicy";
        public const string StreamingDistribution = "AWS::CloudFront::StreamingDistribution";
        public const string TrustStore = "AWS::CloudFront::TrustStore";
        public const string VpcOrigin = "AWS::CloudFront::VpcOrigin";
    }
    public class CloudHSM
    {
        public const string Cluster = "AWS::CloudHSM::Cluster";
    }
    public class CloudHSMV2
    {
        public const string Backup = "AWS::CloudHSMV2::Backup";
    }
    public class CloudTrail
    {
        public const string Channel = "AWS::CloudTrail::Channel";
        public const string Dashboard = "AWS::CloudTrail::Dashboard";
        public const string EventDataStore = "AWS::CloudTrail::EventDataStore";
        public const string ResourcePolicy = "AWS::CloudTrail::ResourcePolicy";
        public const string Trail = "AWS::CloudTrail::Trail";
    }
    public class CloudWatch
    {
        public const string AccessGrant = "AWS::CloudWatch::AccessGrant";
        public const string AccessProfile = "AWS::CloudWatch::AccessProfile";
        public const string Alarm = "AWS::CloudWatch::Alarm";
        public const string AlarmMuteRule = "AWS::CloudWatch::AlarmMuteRule";
        public const string Alert = "AWS::CloudWatch::Alert";
        public const string AnomalyDetector = "AWS::CloudWatch::AnomalyDetector";
        public const string CompositeAlarm = "AWS::CloudWatch::CompositeAlarm";
        public const string Dashboard = "AWS::CloudWatch::Dashboard";
        public const string Domain = "AWS::CloudWatch::Domain";
        public const string DomainAccessGrantForOrganization = "AWS::CloudWatch::DomainAccessGrantForOrganization";
        public const string DomainForOrganization = "AWS::CloudWatch::DomainForOrganization";
        public const string Experiment = "AWS::CloudWatch::Experiment";
        public const string InsightRule = "AWS::CloudWatch::InsightRule";
        public const string Integration = "AWS::CloudWatch::Integration";
        public const string LogAlarm = "AWS::CloudWatch::LogAlarm";
        public const string MetricDataQueryDefinition = "AWS::CloudWatch::MetricDataQueryDefinition";
        public const string MetricStream = "AWS::CloudWatch::MetricStream";
        public const string OTelEnrichment = "AWS::CloudWatch::OTelEnrichment";
        public const string OmniDashboard = "AWS::CloudWatch::OmniDashboard";
        public const string ResourceMetricsConfiguration = "AWS::CloudWatch::ResourceMetricsConfiguration";
        public const string Space = "AWS::CloudWatch::Space";
        public const string View = "AWS::CloudWatch::View";
    }
    public class CodeArtifact
    {
        public const string Domain = "AWS::CodeArtifact::Domain";
        public const string Package = "AWS::CodeArtifact::Package";
        public const string PackageGroup = "AWS::CodeArtifact::PackageGroup";
        public const string Repository = "AWS::CodeArtifact::Repository";
    }
    public class CodeBuild
    {
        public const string Build = "AWS::CodeBuild::Build";
        public const string BuildBatch = "AWS::CodeBuild::BuildBatch";
        public const string Fleet = "AWS::CodeBuild::Fleet";
        public const string Project = "AWS::CodeBuild::Project";
        public const string Report = "AWS::CodeBuild::Report";
        public const string ReportGroup = "AWS::CodeBuild::ReportGroup";
        public const string Sandbox = "AWS::CodeBuild::Sandbox";
        public const string SourceCredential = "AWS::CodeBuild::SourceCredential";
    }
    public class CodeCommit
    {
        public const string Repository = "AWS::CodeCommit::Repository";
    }
    public class CodeConnections
    {
        public const string Connection = "AWS::CodeConnections::Connection";
        public const string Host = "AWS::CodeConnections::Host";
    }
    public class CodeDeploy
    {
        public const string Application = "AWS::CodeDeploy::Application";
        public const string DeploymentConfig = "AWS::CodeDeploy::DeploymentConfig";
        public const string DeploymentGroup = "AWS::CodeDeploy::DeploymentGroup";
    }
    public class CodeGuruProfiler
    {
        public const string ProfilingGroup = "AWS::CodeGuruProfiler::ProfilingGroup";
    }
    public class CodeGuruReviewer
    {
        public const string RepositoryAssociation = "AWS::CodeGuruReviewer::RepositoryAssociation";
    }
    public class CodePipeline
    {
        public const string CustomActionType = "AWS::CodePipeline::CustomActionType";
        public const string Pipeline = "AWS::CodePipeline::Pipeline";
        public const string Webhook = "AWS::CodePipeline::Webhook";
    }
    public class CodeStar
    {
        public const string GitHubRepository = "AWS::CodeStar::GitHubRepository";
    }
    public class CodeStarConnections
    {
        public const string Connection = "AWS::CodeStarConnections::Connection";
        public const string RepositoryLink = "AWS::CodeStarConnections::RepositoryLink";
        public const string SyncConfiguration = "AWS::CodeStarConnections::SyncConfiguration";
    }
    public class CodeStarNotifications
    {
        public const string NotificationRule = "AWS::CodeStarNotifications::NotificationRule";
    }
    public class Cognito
    {
        public const string CIMDPolicy = "AWS::Cognito::CIMDPolicy";
        public const string IdentityPool = "AWS::Cognito::IdentityPool";
        public const string IdentityPoolPrincipalTag = "AWS::Cognito::IdentityPoolPrincipalTag";
        public const string IdentityPoolRoleAttachment = "AWS::Cognito::IdentityPoolRoleAttachment";
        public const string LogDeliveryConfiguration = "AWS::Cognito::LogDeliveryConfiguration";
        public const string ManagedLoginBranding = "AWS::Cognito::ManagedLoginBranding";
        public const string Terms = "AWS::Cognito::Terms";
        public const string UserPool = "AWS::Cognito::UserPool";
        public const string UserPoolClient = "AWS::Cognito::UserPoolClient";
        public const string UserPoolClientSessionConfigurationAttachment = "AWS::Cognito::UserPoolClientSessionConfigurationAttachment";
        public const string UserPoolDomain = "AWS::Cognito::UserPoolDomain";
        public const string UserPoolGroup = "AWS::Cognito::UserPoolGroup";
        public const string UserPoolIdentityProvider = "AWS::Cognito::UserPoolIdentityProvider";
        public const string UserPoolRegionalConfigurationAttachment = "AWS::Cognito::UserPoolRegionalConfigurationAttachment";
        public const string UserPoolReplica = "AWS::Cognito::UserPoolReplica";
        public const string UserPoolResourceServer = "AWS::Cognito::UserPoolResourceServer";
        public const string UserPoolRiskConfigurationAttachment = "AWS::Cognito::UserPoolRiskConfigurationAttachment";
        public const string UserPoolSessionConfigurationAttachment = "AWS::Cognito::UserPoolSessionConfigurationAttachment";
        public const string UserPoolUICustomizationAttachment = "AWS::Cognito::UserPoolUICustomizationAttachment";
        public const string UserPoolUser = "AWS::Cognito::UserPoolUser";
        public const string UserPoolUserToGroupAttachment = "AWS::Cognito::UserPoolUserToGroupAttachment";
    }
    public class Comprehend
    {
        public const string DocumentClassificationJob = "AWS::Comprehend::DocumentClassificationJob";
        public const string DocumentClassifier = "AWS::Comprehend::DocumentClassifier";
        public const string DocumentClassifierEndpoint = "AWS::Comprehend::DocumentClassifierEndpoint";
        public const string DominantLanguageDetectionJob = "AWS::Comprehend::DominantLanguageDetectionJob";
        public const string EntitiesDetectionJob = "AWS::Comprehend::EntitiesDetectionJob";
        public const string EntityRecognizer = "AWS::Comprehend::EntityRecognizer";
        public const string EntityRecognizerEndpoint = "AWS::Comprehend::EntityRecognizerEndpoint";
        public const string Flywheel = "AWS::Comprehend::Flywheel";
        public const string FlywheelDataset = "AWS::Comprehend::FlywheelDataset";
        public const string PiiEntitiesDetectionJob = "AWS::Comprehend::PiiEntitiesDetectionJob";
        public const string SentimentDetectionJob = "AWS::Comprehend::SentimentDetectionJob";
        public const string TargetedSentimentDetectionJob = "AWS::Comprehend::TargetedSentimentDetectionJob";
    }
    public class ComputeOptimizer
    {
        public const string AutomationRule = "AWS::ComputeOptimizer::AutomationRule";
    }
    public class Config
    {
        public const string AggregationAuthorization = "AWS::Config::AggregationAuthorization";
        public const string ConfigRule = "AWS::Config::ConfigRule";
        public const string ConfigurationAggregator = "AWS::Config::ConfigurationAggregator";
        public const string ConfigurationRecorder = "AWS::Config::ConfigurationRecorder";
        public const string ConformancePack = "AWS::Config::ConformancePack";
        public const string Connector = "AWS::Config::Connector";
        public const string DeliveryChannel = "AWS::Config::DeliveryChannel";
        public const string OrganizationConfigRule = "AWS::Config::OrganizationConfigRule";
        public const string OrganizationConformancePack = "AWS::Config::OrganizationConformancePack";
        public const string RemediationConfiguration = "AWS::Config::RemediationConfiguration";
        public const string StoredQuery = "AWS::Config::StoredQuery";
    }
    public class Connect
    {
        public const string AWSManagedView = "AWS::Connect::AWSManagedView";
        public const string AgentStatus = "AWS::Connect::AgentStatus";
        public const string AnalyticsDashboard = "AWS::Connect::AnalyticsDashboard";
        public const string AnalyticsWidget = "AWS::Connect::AnalyticsWidget";
        public const string ApprovedOrigin = "AWS::Connect::ApprovedOrigin";
        public const string ContactFlow = "AWS::Connect::ContactFlow";
        public const string ContactFlowAlias = "AWS::Connect::ContactFlowAlias";
        public const string ContactFlowModule = "AWS::Connect::ContactFlowModule";
        public const string ContactFlowModuleAlias = "AWS::Connect::ContactFlowModuleAlias";
        public const string ContactFlowModuleVersion = "AWS::Connect::ContactFlowModuleVersion";
        public const string ContactFlowVersion = "AWS::Connect::ContactFlowVersion";
        public const string DataLakeAssociation = "AWS::Connect::DataLakeAssociation";
        public const string DataTable = "AWS::Connect::DataTable";
        public const string DataTableAttribute = "AWS::Connect::DataTableAttribute";
        public const string DataTableRecord = "AWS::Connect::DataTableRecord";
        public const string EmailAddress = "AWS::Connect::EmailAddress";
        public const string EvaluationForm = "AWS::Connect::EvaluationForm";
        public const string HoursOfOperation = "AWS::Connect::HoursOfOperation";
        public const string Instance = "AWS::Connect::Instance";
        public const string InstanceStorageConfig = "AWS::Connect::InstanceStorageConfig";
        public const string IntegrationAssociation = "AWS::Connect::IntegrationAssociation";
        public const string Metric = "AWS::Connect::Metric";
        public const string Notification = "AWS::Connect::Notification";
        public const string PhoneNumber = "AWS::Connect::PhoneNumber";
        public const string PredefinedAttribute = "AWS::Connect::PredefinedAttribute";
        public const string Prompt = "AWS::Connect::Prompt";
        public const string Queue = "AWS::Connect::Queue";
        public const string QuickConnect = "AWS::Connect::QuickConnect";
        public const string RoutingProfile = "AWS::Connect::RoutingProfile";
        public const string Rule = "AWS::Connect::Rule";
        public const string SecurityKey = "AWS::Connect::SecurityKey";
        public const string SecurityProfile = "AWS::Connect::SecurityProfile";
        public const string TaskTemplate = "AWS::Connect::TaskTemplate";
        public const string TestCase = "AWS::Connect::TestCase";
        public const string TrafficDistributionGroup = "AWS::Connect::TrafficDistributionGroup";
        public const string UseCase = "AWS::Connect::UseCase";
        public const string User = "AWS::Connect::User";
        public const string UserHierarchyGroup = "AWS::Connect::UserHierarchyGroup";
        public const string UserHierarchyStructure = "AWS::Connect::UserHierarchyStructure";
        public const string View = "AWS::Connect::View";
        public const string ViewVersion = "AWS::Connect::ViewVersion";
        public const string Vocabulary = "AWS::Connect::Vocabulary";
        public const string Workspace = "AWS::Connect::Workspace";
    }
    public class ConnectCampaigns
    {
        public const string Campaign = "AWS::ConnectCampaigns::Campaign";
    }
    public class ConnectCampaignsV2
    {
        public const string Campaign = "AWS::ConnectCampaignsV2::Campaign";
        public const string InstanceIntegration = "AWS::ConnectCampaignsV2::InstanceIntegration";
        public const string InstanceOnboarding = "AWS::ConnectCampaignsV2::InstanceOnboarding";
    }
    public class ControlCatalog
    {
        public const string CommonControl = "AWS::ControlCatalog::CommonControl";
        public const string Control = "AWS::ControlCatalog::Control";
        public const string Objective = "AWS::ControlCatalog::Objective";
    }
    public class ControlTower
    {
        public const string Baseline = "AWS::ControlTower::Baseline";
        public const string EnabledBaseline = "AWS::ControlTower::EnabledBaseline";
        public const string EnabledControl = "AWS::ControlTower::EnabledControl";
        public const string LandingZone = "AWS::ControlTower::LandingZone";
    }
    public class CredentialBroker
    {
        public const string CredentialProvider = "AWS::CredentialBroker::CredentialProvider";
        public const string CredentialProviderPool = "AWS::CredentialBroker::CredentialProviderPool";
    }
    public class CustomerProfiles
    {
        public const string CalculatedAttributeDefinition = "AWS::CustomerProfiles::CalculatedAttributeDefinition";
        public const string Domain = "AWS::CustomerProfiles::Domain";
        public const string DomainObjectType = "AWS::CustomerProfiles::DomainObjectType";
        public const string EventStream = "AWS::CustomerProfiles::EventStream";
        public const string EventTrigger = "AWS::CustomerProfiles::EventTrigger";
        public const string Integration = "AWS::CustomerProfiles::Integration";
        public const string ObjectType = "AWS::CustomerProfiles::ObjectType";
        public const string Recommender = "AWS::CustomerProfiles::Recommender";
        public const string RecommenderFilter = "AWS::CustomerProfiles::RecommenderFilter";
        public const string RecommenderSchema = "AWS::CustomerProfiles::RecommenderSchema";
        public const string SegmentDefinition = "AWS::CustomerProfiles::SegmentDefinition";
    }
    public class DAX
    {
        public const string Cluster = "AWS::DAX::Cluster";
        public const string ParameterGroup = "AWS::DAX::ParameterGroup";
        public const string SubnetGroup = "AWS::DAX::SubnetGroup";
    }
    public class DLM
    {
        public const string LifecyclePolicy = "AWS::DLM::LifecyclePolicy";
    }
    public class DMS
    {
        public const string Certificate = "AWS::DMS::Certificate";
        public const string DataMigration = "AWS::DMS::DataMigration";
        public const string DataProvider = "AWS::DMS::DataProvider";
        public const string Endpoint = "AWS::DMS::Endpoint";
        public const string EventSubscription = "AWS::DMS::EventSubscription";
        public const string InstanceProfile = "AWS::DMS::InstanceProfile";
        public const string MigrationProject = "AWS::DMS::MigrationProject";
        public const string ReplicationConfig = "AWS::DMS::ReplicationConfig";
        public const string ReplicationInstance = "AWS::DMS::ReplicationInstance";
        public const string ReplicationSubnetGroup = "AWS::DMS::ReplicationSubnetGroup";
        public const string ReplicationTask = "AWS::DMS::ReplicationTask";
        public const string ReplicationTaskAssessmentRun = "AWS::DMS::ReplicationTaskAssessmentRun";
    }
    public class DRS
    {
        public const string Job = "AWS::DRS::Job";
        public const string LaunchConfigurationTemplate = "AWS::DRS::LaunchConfigurationTemplate";
        public const string RecoveryInstance = "AWS::DRS::RecoveryInstance";
        public const string RecoveryPlan = "AWS::DRS::RecoveryPlan";
        public const string RecoveryPlanExecution = "AWS::DRS::RecoveryPlanExecution";
        public const string ReplicationConfigurationTemplate = "AWS::DRS::ReplicationConfigurationTemplate";
        public const string SourceNetwork = "AWS::DRS::SourceNetwork";
        public const string SourceServer = "AWS::DRS::SourceServer";
    }
    public class DSQL
    {
        public const string Cluster = "AWS::DSQL::Cluster";
        public const string Stream = "AWS::DSQL::Stream";
    }
    public class DataBrew
    {
        public const string Dataset = "AWS::DataBrew::Dataset";
        public const string Job = "AWS::DataBrew::Job";
        public const string Project = "AWS::DataBrew::Project";
        public const string Recipe = "AWS::DataBrew::Recipe";
        public const string Ruleset = "AWS::DataBrew::Ruleset";
        public const string Schedule = "AWS::DataBrew::Schedule";
    }
    public class DataExchange
    {
        public const string Assets = "AWS::DataExchange::Assets";
        public const string DataSet = "AWS::DataExchange::DataSet";
        public const string EntitledDataSets = "AWS::DataExchange::EntitledDataSets";
        public const string EventAction = "AWS::DataExchange::EventAction";
        public const string Job = "AWS::DataExchange::Job";
    }
    public class DataPipeline
    {
        public const string Pipeline = "AWS::DataPipeline::Pipeline";
    }
    public class DataSync
    {
        public const string Agent = "AWS::DataSync::Agent";
        public const string LocationAzureBlob = "AWS::DataSync::LocationAzureBlob";
        public const string LocationEFS = "AWS::DataSync::LocationEFS";
        public const string LocationFSxLustre = "AWS::DataSync::LocationFSxLustre";
        public const string LocationFSxONTAP = "AWS::DataSync::LocationFSxONTAP";
        public const string LocationFSxOpenZFS = "AWS::DataSync::LocationFSxOpenZFS";
        public const string LocationFSxWindows = "AWS::DataSync::LocationFSxWindows";
        public const string LocationHDFS = "AWS::DataSync::LocationHDFS";
        public const string LocationNFS = "AWS::DataSync::LocationNFS";
        public const string LocationObjectStorage = "AWS::DataSync::LocationObjectStorage";
        public const string LocationS3 = "AWS::DataSync::LocationS3";
        public const string LocationSMB = "AWS::DataSync::LocationSMB";
        public const string Task = "AWS::DataSync::Task";
        public const string TaskExecution = "AWS::DataSync::TaskExecution";
    }
    public class DataZone
    {
        public const string Connection = "AWS::DataZone::Connection";
        public const string DataSource = "AWS::DataZone::DataSource";
        public const string Domain = "AWS::DataZone::Domain";
        public const string DomainUnit = "AWS::DataZone::DomainUnit";
        public const string Environment = "AWS::DataZone::Environment";
        public const string EnvironmentActions = "AWS::DataZone::EnvironmentActions";
        public const string EnvironmentBlueprintConfiguration = "AWS::DataZone::EnvironmentBlueprintConfiguration";
        public const string EnvironmentProfile = "AWS::DataZone::EnvironmentProfile";
        public const string FormType = "AWS::DataZone::FormType";
        public const string GroupProfile = "AWS::DataZone::GroupProfile";
        public const string Owner = "AWS::DataZone::Owner";
        public const string PolicyGrant = "AWS::DataZone::PolicyGrant";
        public const string Project = "AWS::DataZone::Project";
        public const string ProjectMembership = "AWS::DataZone::ProjectMembership";
        public const string ProjectProfile = "AWS::DataZone::ProjectProfile";
        public const string SubscriptionTarget = "AWS::DataZone::SubscriptionTarget";
        public const string UserProfile = "AWS::DataZone::UserProfile";
    }
    public class Deadline
    {
        public const string Budget = "AWS::Deadline::Budget";
        public const string Farm = "AWS::Deadline::Farm";
        public const string Fleet = "AWS::Deadline::Fleet";
        public const string Job = "AWS::Deadline::Job";
        public const string LicenseEndpoint = "AWS::Deadline::LicenseEndpoint";
        public const string Limit = "AWS::Deadline::Limit";
        public const string MeteredProduct = "AWS::Deadline::MeteredProduct";
        public const string Monitor = "AWS::Deadline::Monitor";
        public const string Queue = "AWS::Deadline::Queue";
        public const string QueueEnvironment = "AWS::Deadline::QueueEnvironment";
        public const string QueueFleetAssociation = "AWS::Deadline::QueueFleetAssociation";
        public const string QueueLimitAssociation = "AWS::Deadline::QueueLimitAssociation";
        public const string StorageProfile = "AWS::Deadline::StorageProfile";
        public const string Volume = "AWS::Deadline::Volume";
        public const string Worker = "AWS::Deadline::Worker";
    }
    public class Detective
    {
        public const string Graph = "AWS::Detective::Graph";
        public const string MemberInvitation = "AWS::Detective::MemberInvitation";
        public const string OrganizationAdmin = "AWS::Detective::OrganizationAdmin";
    }
    public class DevOpsAgent
    {
        public const string AgentSpace = "AWS::DevOpsAgent::AgentSpace";
        public const string Asset = "AWS::DevOpsAgent::Asset";
        public const string Association = "AWS::DevOpsAgent::Association";
        public const string PrivateConnection = "AWS::DevOpsAgent::PrivateConnection";
        public const string Service = "AWS::DevOpsAgent::Service";
        public const string Trigger = "AWS::DevOpsAgent::Trigger";
    }
    public class DevOpsGuru
    {
        public const string LogAnomalyDetectionIntegration = "AWS::DevOpsGuru::LogAnomalyDetectionIntegration";
        public const string NotificationChannel = "AWS::DevOpsGuru::NotificationChannel";
        public const string ResourceCollection = "AWS::DevOpsGuru::ResourceCollection";
    }
    public class DirectConnect
    {
        public const string Connection = "AWS::DirectConnect::Connection";
        public const string DirectConnectGateway = "AWS::DirectConnect::DirectConnectGateway";
        public const string DirectConnectGatewayAssociation = "AWS::DirectConnect::DirectConnectGatewayAssociation";
        public const string Lag = "AWS::DirectConnect::Lag";
        public const string PrivateVirtualInterface = "AWS::DirectConnect::PrivateVirtualInterface";
        public const string PublicVirtualInterface = "AWS::DirectConnect::PublicVirtualInterface";
        public const string ResiliencyGroup = "AWS::DirectConnect::ResiliencyGroup";
        public const string TransitVirtualInterface = "AWS::DirectConnect::TransitVirtualInterface";
    }
    public class DirectoryService
    {
        public const string MicrosoftAD = "AWS::DirectoryService::MicrosoftAD";
        public const string SimpleAD = "AWS::DirectoryService::SimpleAD";
    }
    public class DocDB
    {
        public const string DBCluster = "AWS::DocDB::DBCluster";
        public const string DBClusterParameterGroup = "AWS::DocDB::DBClusterParameterGroup";
        public const string DBInstance = "AWS::DocDB::DBInstance";
        public const string DBSubnetGroup = "AWS::DocDB::DBSubnetGroup";
        public const string EventSubscription = "AWS::DocDB::EventSubscription";
        public const string GlobalCluster = "AWS::DocDB::GlobalCluster";
    }
    public class DocDBElastic
    {
        public const string Cluster = "AWS::DocDBElastic::Cluster";
        public const string ClusterSnapshot = "AWS::DocDBElastic::ClusterSnapshot";
    }
    public class DynamoDB
    {
        public const string Backup = "AWS::DynamoDB::Backup";
        public const string Export = "AWS::DynamoDB::Export";
        public const string GlobalTable = "AWS::DynamoDB::GlobalTable";
        public const string Stream = "AWS::DynamoDB::Stream";
        public const string Table = "AWS::DynamoDB::Table";
    }
    public class EC2
    {
        public const string ApplicationStatusCheck = "AWS::EC2::ApplicationStatusCheck";
        public const string CapacityManagerDataExport = "AWS::EC2::CapacityManagerDataExport";
        public const string CapacityReservation = "AWS::EC2::CapacityReservation";
        public const string CapacityReservationFleet = "AWS::EC2::CapacityReservationFleet";
        public const string CarrierGateway = "AWS::EC2::CarrierGateway";
        public const string ClientVpnAuthorizationRule = "AWS::EC2::ClientVpnAuthorizationRule";
        public const string ClientVpnEndpoint = "AWS::EC2::ClientVpnEndpoint";
        public const string ClientVpnRoute = "AWS::EC2::ClientVpnRoute";
        public const string ClientVpnTargetNetworkAssociation = "AWS::EC2::ClientVpnTargetNetworkAssociation";
        public const string CustomerGateway = "AWS::EC2::CustomerGateway";
        public const string DHCPOptions = "AWS::EC2::DHCPOptions";
        public const string DeclarativePoliciesReport = "AWS::EC2::DeclarativePoliciesReport";
        public const string EC2Fleet = "AWS::EC2::EC2Fleet";
        public const string EIP = "AWS::EC2::EIP";
        public const string EIPAssociation = "AWS::EC2::EIPAssociation";
        public const string EgressOnlyInternetGateway = "AWS::EC2::EgressOnlyInternetGateway";
        public const string EnclaveCertificateIamRoleAssociation = "AWS::EC2::EnclaveCertificateIamRoleAssociation";
        public const string ExportImageTask = "AWS::EC2::ExportImageTask";
        public const string ExportInstanceTask = "AWS::EC2::ExportInstanceTask";
        public const string FcaPolicy = "AWS::EC2::FcaPolicy";
        public const string FcaPolicyAssociation = "AWS::EC2::FcaPolicyAssociation";
        public const string FlowLog = "AWS::EC2::FlowLog";
        public const string FpgaImage = "AWS::EC2::FpgaImage";
        public const string GatewayRouteTableAssociation = "AWS::EC2::GatewayRouteTableAssociation";
        public const string Host = "AWS::EC2::Host";
        public const string HostReservation = "AWS::EC2::HostReservation";
        public const string IPAM = "AWS::EC2::IPAM";
        public const string IPAMAllocation = "AWS::EC2::IPAMAllocation";
        public const string IPAMPool = "AWS::EC2::IPAMPool";
        public const string IPAMPoolCidr = "AWS::EC2::IPAMPoolCidr";
        public const string IPAMPrefixListResolver = "AWS::EC2::IPAMPrefixListResolver";
        public const string IPAMPrefixListResolverTarget = "AWS::EC2::IPAMPrefixListResolverTarget";
        public const string IPAMResourceDiscovery = "AWS::EC2::IPAMResourceDiscovery";
        public const string IPAMResourceDiscoveryAssociation = "AWS::EC2::IPAMResourceDiscoveryAssociation";
        public const string IPAMScope = "AWS::EC2::IPAMScope";
        public const string IPv4Pool = "AWS::EC2::IPv4Pool";
        public const string IPv6Pool = "AWS::EC2::IPv6Pool";
        public const string Image = "AWS::EC2::Image";
        public const string ImageUsageReport = "AWS::EC2::ImageUsageReport";
        public const string ImportImageTask = "AWS::EC2::ImportImageTask";
        public const string ImportSnapshotTask = "AWS::EC2::ImportSnapshotTask";
        public const string Instance = "AWS::EC2::Instance";
        public const string InstanceConnectEndpoint = "AWS::EC2::InstanceConnectEndpoint";
        public const string InstanceEventWindow = "AWS::EC2::InstanceEventWindow";
        public const string InternetGateway = "AWS::EC2::InternetGateway";
        public const string IpPoolRouteTableAssociation = "AWS::EC2::IpPoolRouteTableAssociation";
        public const string IpamExternalResourceVerificationToken = "AWS::EC2::IpamExternalResourceVerificationToken";
        public const string IpamInternetRegistryAssociation = "AWS::EC2::IpamInternetRegistryAssociation";
        public const string KeyPair = "AWS::EC2::KeyPair";
        public const string LaunchTemplate = "AWS::EC2::LaunchTemplate";
        public const string LocalGateway = "AWS::EC2::LocalGateway";
        public const string LocalGatewayRoute = "AWS::EC2::LocalGatewayRoute";
        public const string LocalGatewayRouteTable = "AWS::EC2::LocalGatewayRouteTable";
        public const string LocalGatewayRouteTableVPCAssociation = "AWS::EC2::LocalGatewayRouteTableVPCAssociation";
        public const string LocalGatewayRouteTableVirtualInterfaceGroupAssociation = "AWS::EC2::LocalGatewayRouteTableVirtualInterfaceGroupAssociation";
        public const string LocalGatewayVirtualInterface = "AWS::EC2::LocalGatewayVirtualInterface";
        public const string LocalGatewayVirtualInterfaceGroup = "AWS::EC2::LocalGatewayVirtualInterfaceGroup";
        public const string NatGateway = "AWS::EC2::NatGateway";
        public const string NetworkAcl = "AWS::EC2::NetworkAcl";
        public const string NetworkAclEntry = "AWS::EC2::NetworkAclEntry";
        public const string NetworkInsightsAccessScope = "AWS::EC2::NetworkInsightsAccessScope";
        public const string NetworkInsightsAccessScopeAnalysis = "AWS::EC2::NetworkInsightsAccessScopeAnalysis";
        public const string NetworkInsightsAnalysis = "AWS::EC2::NetworkInsightsAnalysis";
        public const string NetworkInsightsPath = "AWS::EC2::NetworkInsightsPath";
        public const string NetworkInterface = "AWS::EC2::NetworkInterface";
        public const string NetworkInterfaceAttachment = "AWS::EC2::NetworkInterfaceAttachment";
        public const string NetworkInterfacePermission = "AWS::EC2::NetworkInterfacePermission";
        public const string NetworkPerformanceMetricSubscription = "AWS::EC2::NetworkPerformanceMetricSubscription";
        public const string OutpostLag = "AWS::EC2::OutpostLag";
        public const string PlacementGroup = "AWS::EC2::PlacementGroup";
        public const string PrefixList = "AWS::EC2::PrefixList";
        public const string ReplaceRootVolumeTask = "AWS::EC2::ReplaceRootVolumeTask";
        public const string ReservedInstances = "AWS::EC2::ReservedInstances";
        public const string Route = "AWS::EC2::Route";
        public const string RouteServer = "AWS::EC2::RouteServer";
        public const string RouteServerAssociation = "AWS::EC2::RouteServerAssociation";
        public const string RouteServerEndpoint = "AWS::EC2::RouteServerEndpoint";
        public const string RouteServerPeer = "AWS::EC2::RouteServerPeer";
        public const string RouteServerPropagation = "AWS::EC2::RouteServerPropagation";
        public const string RouteTable = "AWS::EC2::RouteTable";
        public const string SecurityGroup = "AWS::EC2::SecurityGroup";
        public const string SecurityGroupEgress = "AWS::EC2::SecurityGroupEgress";
        public const string SecurityGroupIngress = "AWS::EC2::SecurityGroupIngress";
        public const string SecurityGroupVpcAssociation = "AWS::EC2::SecurityGroupVpcAssociation";
        public const string Snapshot = "AWS::EC2::Snapshot";
        public const string SnapshotBlockPublicAccess = "AWS::EC2::SnapshotBlockPublicAccess";
        public const string SpotFleet = "AWS::EC2::SpotFleet";
        public const string SpotInstancesRequest = "AWS::EC2::SpotInstancesRequest";
        public const string SqlHaStandbyDetectedInstance = "AWS::EC2::SqlHaStandbyDetectedInstance";
        public const string Subnet = "AWS::EC2::Subnet";
        public const string SubnetCidrBlock = "AWS::EC2::SubnetCidrBlock";
        public const string SubnetCidrReservation = "AWS::EC2::SubnetCidrReservation";
        public const string SubnetNetworkAclAssociation = "AWS::EC2::SubnetNetworkAclAssociation";
        public const string SubnetRouteTableAssociation = "AWS::EC2::SubnetRouteTableAssociation";
        public const string TrafficMirrorFilter = "AWS::EC2::TrafficMirrorFilter";
        public const string TrafficMirrorFilterRule = "AWS::EC2::TrafficMirrorFilterRule";
        public const string TrafficMirrorSession = "AWS::EC2::TrafficMirrorSession";
        public const string TrafficMirrorTarget = "AWS::EC2::TrafficMirrorTarget";
        public const string TransitGateway = "AWS::EC2::TransitGateway";
        public const string TransitGatewayAttachment = "AWS::EC2::TransitGatewayAttachment";
        public const string TransitGatewayAttachmentNatConfiguration = "AWS::EC2::TransitGatewayAttachmentNatConfiguration";
        public const string TransitGatewayConnect = "AWS::EC2::TransitGatewayConnect";
        public const string TransitGatewayConnectPeer = "AWS::EC2::TransitGatewayConnectPeer";
        public const string TransitGatewayMeteringPolicy = "AWS::EC2::TransitGatewayMeteringPolicy";
        public const string TransitGatewayMeteringPolicyEntry = "AWS::EC2::TransitGatewayMeteringPolicyEntry";
        public const string TransitGatewayMulticastDomain = "AWS::EC2::TransitGatewayMulticastDomain";
        public const string TransitGatewayMulticastDomainAssociation = "AWS::EC2::TransitGatewayMulticastDomainAssociation";
        public const string TransitGatewayMulticastGroupMember = "AWS::EC2::TransitGatewayMulticastGroupMember";
        public const string TransitGatewayMulticastGroupSource = "AWS::EC2::TransitGatewayMulticastGroupSource";
        public const string TransitGatewayNetworkFunctionAttachment = "AWS::EC2::TransitGatewayNetworkFunctionAttachment";
        public const string TransitGatewayPeeringAttachment = "AWS::EC2::TransitGatewayPeeringAttachment";
        public const string TransitGatewayPolicyTable = "AWS::EC2::TransitGatewayPolicyTable";
        public const string TransitGatewayPolicyTableAssociation = "AWS::EC2::TransitGatewayPolicyTableAssociation";
        public const string TransitGatewayPolicyTableEntry = "AWS::EC2::TransitGatewayPolicyTableEntry";
        public const string TransitGatewayRoute = "AWS::EC2::TransitGatewayRoute";
        public const string TransitGatewayRouteTable = "AWS::EC2::TransitGatewayRouteTable";
        public const string TransitGatewayRouteTableAnnouncement = "AWS::EC2::TransitGatewayRouteTableAnnouncement";
        public const string TransitGatewayRouteTableAssociation = "AWS::EC2::TransitGatewayRouteTableAssociation";
        public const string TransitGatewayRouteTablePropagation = "AWS::EC2::TransitGatewayRouteTablePropagation";
        public const string TransitGatewayVpcAttachment = "AWS::EC2::TransitGatewayVpcAttachment";
        public const string VPC = "AWS::EC2::VPC";
        public const string VPCBlockPublicAccessExclusion = "AWS::EC2::VPCBlockPublicAccessExclusion";
        public const string VPCBlockPublicAccessOptions = "AWS::EC2::VPCBlockPublicAccessOptions";
        public const string VPCCidrBlock = "AWS::EC2::VPCCidrBlock";
        public const string VPCDHCPOptionsAssociation = "AWS::EC2::VPCDHCPOptionsAssociation";
        public const string VPCEncryptionControl = "AWS::EC2::VPCEncryptionControl";
        public const string VPCEndpoint = "AWS::EC2::VPCEndpoint";
        public const string VPCEndpointConnection = "AWS::EC2::VPCEndpointConnection";
        public const string VPCEndpointConnectionNotification = "AWS::EC2::VPCEndpointConnectionNotification";
        public const string VPCEndpointService = "AWS::EC2::VPCEndpointService";
        public const string VPCEndpointServicePermissions = "AWS::EC2::VPCEndpointServicePermissions";
        public const string VPCGatewayAttachment = "AWS::EC2::VPCGatewayAttachment";
        public const string VPCPeeringConnection = "AWS::EC2::VPCPeeringConnection";
        public const string VPNConcentrator = "AWS::EC2::VPNConcentrator";
        public const string VPNConnection = "AWS::EC2::VPNConnection";
        public const string VPNConnectionRoute = "AWS::EC2::VPNConnectionRoute";
        public const string VPNGateway = "AWS::EC2::VPNGateway";
        public const string VPNGatewayRoutePropagation = "AWS::EC2::VPNGatewayRoutePropagation";
        public const string VerifiedAccessEndpoint = "AWS::EC2::VerifiedAccessEndpoint";
        public const string VerifiedAccessGroup = "AWS::EC2::VerifiedAccessGroup";
        public const string VerifiedAccessInstance = "AWS::EC2::VerifiedAccessInstance";
        public const string VerifiedAccessTrustProvider = "AWS::EC2::VerifiedAccessTrustProvider";
        public const string Volume = "AWS::EC2::Volume";
        public const string VolumeAttachment = "AWS::EC2::VolumeAttachment";
        public const string VpnConnectionDeviceType = "AWS::EC2::VpnConnectionDeviceType";
    }
    public class ECR
    {
        public const string PublicPremiumRepository = "AWS::ECR::PublicPremiumRepository";
        public const string PublicRepository = "AWS::ECR::PublicRepository";
        public const string PullThroughCacheRule = "AWS::ECR::PullThroughCacheRule";
        public const string PullTimeUpdateExclusion = "AWS::ECR::PullTimeUpdateExclusion";
        public const string RegistryPolicy = "AWS::ECR::RegistryPolicy";
        public const string RegistryScanningConfiguration = "AWS::ECR::RegistryScanningConfiguration";
        public const string ReplicationConfiguration = "AWS::ECR::ReplicationConfiguration";
        public const string Repository = "AWS::ECR::Repository";
        public const string RepositoryCreationTemplate = "AWS::ECR::RepositoryCreationTemplate";
        public const string SigningConfiguration = "AWS::ECR::SigningConfiguration";
    }
    public class ECRPublic
    {
        public const string Registry = "AWS::ECRPublic::Registry";
    }
    public class ECS
    {
        public const string CapacityProvider = "AWS::ECS::CapacityProvider";
        public const string Cluster = "AWS::ECS::Cluster";
        public const string ClusterCapacityProviderAssociations = "AWS::ECS::ClusterCapacityProviderAssociations";
        public const string ContainerInstance = "AWS::ECS::ContainerInstance";
        public const string Daemon = "AWS::ECS::Daemon";
        public const string DaemonDeployment = "AWS::ECS::DaemonDeployment";
        public const string DaemonRevision = "AWS::ECS::DaemonRevision";
        public const string DaemonTaskDefinition = "AWS::ECS::DaemonTaskDefinition";
        public const string ExpressGatewayService = "AWS::ECS::ExpressGatewayService";
        public const string Gateway = "AWS::ECS::Gateway";
        public const string GatewayClusterAssociations = "AWS::ECS::GatewayClusterAssociations";
        public const string PrimaryTaskSet = "AWS::ECS::PrimaryTaskSet";
        public const string Service = "AWS::ECS::Service";
        public const string ServiceDeployment = "AWS::ECS::ServiceDeployment";
        public const string ServiceRevision = "AWS::ECS::ServiceRevision";
        public const string Task = "AWS::ECS::Task";
        public const string TaskDefinition = "AWS::ECS::TaskDefinition";
        public const string TaskSet = "AWS::ECS::TaskSet";
    }
    public class EFS
    {
        public const string AccessPoint = "AWS::EFS::AccessPoint";
        public const string FileSystem = "AWS::EFS::FileSystem";
        public const string MountTarget = "AWS::EFS::MountTarget";
    }
    public class EKS
    {
        public const string AccessEntry = "AWS::EKS::AccessEntry";
        public const string Addon = "AWS::EKS::Addon";
        public const string Capability = "AWS::EKS::Capability";
        public const string CertificateAuthority = "AWS::EKS::CertificateAuthority";
        public const string Cluster = "AWS::EKS::Cluster";
        public const string EksAnywhereSubscription = "AWS::EKS::EksAnywhereSubscription";
        public const string FargateProfile = "AWS::EKS::FargateProfile";
        public const string IdentityProviderConfig = "AWS::EKS::IdentityProviderConfig";
        public const string Nodegroup = "AWS::EKS::Nodegroup";
        public const string PodIdentityAssociation = "AWS::EKS::PodIdentityAssociation";
    }
    public class EMR
    {
        public const string Cluster = "AWS::EMR::Cluster";
        public const string InstanceFleetConfig = "AWS::EMR::InstanceFleetConfig";
        public const string InstanceGroupConfig = "AWS::EMR::InstanceGroupConfig";
        public const string NotebookExecution = "AWS::EMR::NotebookExecution";
        public const string SecurityConfiguration = "AWS::EMR::SecurityConfiguration";
        public const string Session = "AWS::EMR::Session";
        public const string Step = "AWS::EMR::Step";
        public const string Studio = "AWS::EMR::Studio";
        public const string StudioSessionMapping = "AWS::EMR::StudioSessionMapping";
        public const string WALWorkspace = "AWS::EMR::WALWorkspace";
    }
    public class EMRContainers
    {
        public const string Endpoint = "AWS::EMRContainers::Endpoint";
        public const string JobRun = "AWS::EMRContainers::JobRun";
        public const string JobTemplate = "AWS::EMRContainers::JobTemplate";
        public const string SecurityConfiguration = "AWS::EMRContainers::SecurityConfiguration";
        public const string VirtualCluster = "AWS::EMRContainers::VirtualCluster";
    }
    public class EMRServerless
    {
        public const string Application = "AWS::EMRServerless::Application";
        public const string JobRun = "AWS::EMRServerless::JobRun";
        public const string Session = "AWS::EMRServerless::Session";
    }
    public class EVS
    {
        public const string Environment = "AWS::EVS::Environment";
    }
    public class ElastiCache
    {
        public const string CacheCluster = "AWS::ElastiCache::CacheCluster";
        public const string GlobalReplicationGroup = "AWS::ElastiCache::GlobalReplicationGroup";
        public const string ParameterGroup = "AWS::ElastiCache::ParameterGroup";
        public const string ReplicationGroup = "AWS::ElastiCache::ReplicationGroup";
        public const string ReservedCacheNode = "AWS::ElastiCache::ReservedCacheNode";
        public const string SecurityGroup = "AWS::ElastiCache::SecurityGroup";
        public const string SecurityGroupIngress = "AWS::ElastiCache::SecurityGroupIngress";
        public const string ServerlessCache = "AWS::ElastiCache::ServerlessCache";
        public const string ServerlessCacheSnapshot = "AWS::ElastiCache::ServerlessCacheSnapshot";
        public const string Snapshot = "AWS::ElastiCache::Snapshot";
        public const string SubnetGroup = "AWS::ElastiCache::SubnetGroup";
        public const string User = "AWS::ElastiCache::User";
        public const string UserGroup = "AWS::ElastiCache::UserGroup";
    }
    public class ElasticBeanstalk
    {
        public const string Application = "AWS::ElasticBeanstalk::Application";
        public const string ApplicationVersion = "AWS::ElasticBeanstalk::ApplicationVersion";
        public const string ConfigurationTemplate = "AWS::ElasticBeanstalk::ConfigurationTemplate";
        public const string Environment = "AWS::ElasticBeanstalk::Environment";
    }
    public class ElasticLoadBalancing
    {
        public const string LoadBalancer = "AWS::ElasticLoadBalancing::LoadBalancer";
    }
    public class ElasticLoadBalancingProxy
    {
        public const string CertificateAssociation = "AWS::ElasticLoadBalancingProxy::CertificateAssociation";
        public const string Proxy = "AWS::ElasticLoadBalancingProxy::Proxy";
    }
    public class ElasticLoadBalancingV2
    {
        public const string Listener = "AWS::ElasticLoadBalancingV2::Listener";
        public const string ListenerCertificate = "AWS::ElasticLoadBalancingV2::ListenerCertificate";
        public const string ListenerRule = "AWS::ElasticLoadBalancingV2::ListenerRule";
        public const string LoadBalancer = "AWS::ElasticLoadBalancingV2::LoadBalancer";
        public const string TargetGroup = "AWS::ElasticLoadBalancingV2::TargetGroup";
        public const string TrustStore = "AWS::ElasticLoadBalancingV2::TrustStore";
        public const string TrustStoreRevocation = "AWS::ElasticLoadBalancingV2::TrustStoreRevocation";
    }
    public class Elasticsearch
    {
        public const string Domain = "AWS::Elasticsearch::Domain";
    }
    public class ElementalInference
    {
        public const string Dictionary = "AWS::ElementalInference::Dictionary";
        public const string Feed = "AWS::ElementalInference::Feed";
    }
    public class EntityResolution
    {
        public const string IdMappingWorkflow = "AWS::EntityResolution::IdMappingWorkflow";
        public const string IdNamespace = "AWS::EntityResolution::IdNamespace";
        public const string MatchingWorkflow = "AWS::EntityResolution::MatchingWorkflow";
        public const string PolicyStatement = "AWS::EntityResolution::PolicyStatement";
        public const string SchemaMapping = "AWS::EntityResolution::SchemaMapping";
    }
    public class EventSchemas
    {
        public const string Discoverer = "AWS::EventSchemas::Discoverer";
        public const string Registry = "AWS::EventSchemas::Registry";
        public const string RegistryPolicy = "AWS::EventSchemas::RegistryPolicy";
        public const string Schema = "AWS::EventSchemas::Schema";
    }
    public class Events
    {
        public const string ApiDestination = "AWS::Events::ApiDestination";
        public const string Archive = "AWS::Events::Archive";
        public const string Connection = "AWS::Events::Connection";
        public const string Endpoint = "AWS::Events::Endpoint";
        public const string EventBus = "AWS::Events::EventBus";
        public const string EventBusPolicy = "AWS::Events::EventBusPolicy";
        public const string EventSource = "AWS::Events::EventSource";
        public const string Replay = "AWS::Events::Replay";
        public const string Rule = "AWS::Events::Rule";
    }
    public class EventsV2
    {
        public const string EventBus = "AWS::EventsV2::EventBus";
        public const string EventSource = "AWS::EventsV2::EventSource";
        public const string ResourcePolicy = "AWS::EventsV2::ResourcePolicy";
        public const string Subscriber = "AWS::EventsV2::Subscriber";
    }
    public class Evidently
    {
        public const string Experiment = "AWS::Evidently::Experiment";
        public const string Feature = "AWS::Evidently::Feature";
        public const string Launch = "AWS::Evidently::Launch";
        public const string Project = "AWS::Evidently::Project";
        public const string Segment = "AWS::Evidently::Segment";
    }
    public class FIS
    {
        public const string Action = "AWS::FIS::Action";
        public const string Experiment = "AWS::FIS::Experiment";
        public const string ExperimentTemplate = "AWS::FIS::ExperimentTemplate";
        public const string SafetyLever = "AWS::FIS::SafetyLever";
        public const string TargetAccountConfiguration = "AWS::FIS::TargetAccountConfiguration";
    }
    public class FMS
    {
        public const string ApplicationsList = "AWS::FMS::ApplicationsList";
        public const string NotificationChannel = "AWS::FMS::NotificationChannel";
        public const string Policy = "AWS::FMS::Policy";
        public const string ProtocolsList = "AWS::FMS::ProtocolsList";
        public const string ResourceSet = "AWS::FMS::ResourceSet";
    }
    public class FSx
    {
        public const string Backup = "AWS::FSx::Backup";
        public const string ClusterPeer = "AWS::FSx::ClusterPeer";
        public const string DataRepositoryAssociation = "AWS::FSx::DataRepositoryAssociation";
        public const string FileCache = "AWS::FSx::FileCache";
        public const string FileSystem = "AWS::FSx::FileSystem";
        public const string S3AccessPointAttachment = "AWS::FSx::S3AccessPointAttachment";
        public const string SnapmirrorPolicy = "AWS::FSx::SnapmirrorPolicy";
        public const string SnapmirrorRelationship = "AWS::FSx::SnapmirrorRelationship";
        public const string Snapshot = "AWS::FSx::Snapshot";
        public const string SnapshotPolicy = "AWS::FSx::SnapshotPolicy";
        public const string StorageVirtualMachine = "AWS::FSx::StorageVirtualMachine";
        public const string StorageVirtualMachinePeer = "AWS::FSx::StorageVirtualMachinePeer";
        public const string Task = "AWS::FSx::Task";
        public const string Volume = "AWS::FSx::Volume";
    }
    public class FinSpace
    {
        public const string Environment = "AWS::FinSpace::Environment";
    }
    public class Forecast
    {
        public const string Dataset = "AWS::Forecast::Dataset";
        public const string DatasetGroup = "AWS::Forecast::DatasetGroup";
    }
    public class FraudDetector
    {
        public const string Detector = "AWS::FraudDetector::Detector";
        public const string EntityType = "AWS::FraudDetector::EntityType";
        public const string EventType = "AWS::FraudDetector::EventType";
        public const string Label = "AWS::FraudDetector::Label";
        public const string List = "AWS::FraudDetector::List";
        public const string Outcome = "AWS::FraudDetector::Outcome";
        public const string Variable = "AWS::FraudDetector::Variable";
    }
    public class GameLift
    {
        public const string Alias = "AWS::GameLift::Alias";
        public const string Build = "AWS::GameLift::Build";
        public const string ContainerFleet = "AWS::GameLift::ContainerFleet";
        public const string ContainerGroupDefinition = "AWS::GameLift::ContainerGroupDefinition";
        public const string Fleet = "AWS::GameLift::Fleet";
        public const string GameServerGroup = "AWS::GameLift::GameServerGroup";
        public const string GameSessionQueue = "AWS::GameLift::GameSessionQueue";
        public const string Location = "AWS::GameLift::Location";
        public const string MatchmakingConfiguration = "AWS::GameLift::MatchmakingConfiguration";
        public const string MatchmakingRuleSet = "AWS::GameLift::MatchmakingRuleSet";
        public const string Script = "AWS::GameLift::Script";
    }
    public class GlobalAccelerator
    {
        public const string Accelerator = "AWS::GlobalAccelerator::Accelerator";
        public const string CrossAccountAttachment = "AWS::GlobalAccelerator::CrossAccountAttachment";
        public const string EndpointGroup = "AWS::GlobalAccelerator::EndpointGroup";
        public const string Listener = "AWS::GlobalAccelerator::Listener";
    }
    public class Glue
    {
        public const string Blueprint = "AWS::Glue::Blueprint";
        public const string Catalog = "AWS::Glue::Catalog";
        public const string Classifier = "AWS::Glue::Classifier";
        public const string Connection = "AWS::Glue::Connection";
        public const string ConnectionType = "AWS::Glue::ConnectionType";
        public const string Crawler = "AWS::Glue::Crawler";
        public const string CustomEntityType = "AWS::Glue::CustomEntityType";
        public const string DataCatalogEncryptionSettings = "AWS::Glue::DataCatalogEncryptionSettings";
        public const string DataQualityRuleset = "AWS::Glue::DataQualityRuleset";
        public const string Database = "AWS::Glue::Database";
        public const string DevEndpoint = "AWS::Glue::DevEndpoint";
        public const string IdentityCenterConfiguration = "AWS::Glue::IdentityCenterConfiguration";
        public const string Integration = "AWS::Glue::Integration";
        public const string IntegrationResourceProperty = "AWS::Glue::IntegrationResourceProperty";
        public const string Job = "AWS::Glue::Job";
        public const string MLTransform = "AWS::Glue::MLTransform";
        public const string Partition = "AWS::Glue::Partition";
        public const string Registry = "AWS::Glue::Registry";
        public const string Schema = "AWS::Glue::Schema";
        public const string SchemaVersion = "AWS::Glue::SchemaVersion";
        public const string SchemaVersionMetadata = "AWS::Glue::SchemaVersionMetadata";
        public const string SecurityConfiguration = "AWS::Glue::SecurityConfiguration";
        public const string Session = "AWS::Glue::Session";
        public const string Table = "AWS::Glue::Table";
        public const string TableOptimizer = "AWS::Glue::TableOptimizer";
        public const string TableVersion = "AWS::Glue::TableVersion";
        public const string Trigger = "AWS::Glue::Trigger";
        public const string UsageProfile = "AWS::Glue::UsageProfile";
        public const string UserDefinedFunction = "AWS::Glue::UserDefinedFunction";
        public const string Workflow = "AWS::Glue::Workflow";
    }
    public class Grafana
    {
        public const string Workspace = "AWS::Grafana::Workspace";
    }
    public class Greengrass
    {
        public const string ConnectorDefinition = "AWS::Greengrass::ConnectorDefinition";
        public const string ConnectorDefinitionVersion = "AWS::Greengrass::ConnectorDefinitionVersion";
        public const string CoreDefinition = "AWS::Greengrass::CoreDefinition";
        public const string CoreDefinitionVersion = "AWS::Greengrass::CoreDefinitionVersion";
        public const string DeviceDefinition = "AWS::Greengrass::DeviceDefinition";
        public const string DeviceDefinitionVersion = "AWS::Greengrass::DeviceDefinitionVersion";
        public const string FunctionDefinition = "AWS::Greengrass::FunctionDefinition";
        public const string FunctionDefinitionVersion = "AWS::Greengrass::FunctionDefinitionVersion";
        public const string Group = "AWS::Greengrass::Group";
        public const string GroupVersion = "AWS::Greengrass::GroupVersion";
        public const string LoggerDefinition = "AWS::Greengrass::LoggerDefinition";
        public const string LoggerDefinitionVersion = "AWS::Greengrass::LoggerDefinitionVersion";
        public const string ResourceDefinition = "AWS::Greengrass::ResourceDefinition";
        public const string ResourceDefinitionVersion = "AWS::Greengrass::ResourceDefinitionVersion";
        public const string SubscriptionDefinition = "AWS::Greengrass::SubscriptionDefinition";
        public const string SubscriptionDefinitionVersion = "AWS::Greengrass::SubscriptionDefinitionVersion";
    }
    public class GreengrassV2
    {
        public const string Component = "AWS::GreengrassV2::Component";
        public const string ComponentVersion = "AWS::GreengrassV2::ComponentVersion";
        public const string CoreDevice = "AWS::GreengrassV2::CoreDevice";
        public const string Deployment = "AWS::GreengrassV2::Deployment";
    }
    public class GroundStation
    {
        public const string Config = "AWS::GroundStation::Config";
        public const string DataflowEndpointGroup = "AWS::GroundStation::DataflowEndpointGroup";
        public const string DataflowEndpointGroupV2 = "AWS::GroundStation::DataflowEndpointGroupV2";
        public const string MissionProfile = "AWS::GroundStation::MissionProfile";
        public const string Satellite = "AWS::GroundStation::Satellite";
    }
    public class GuardDuty
    {
        public const string CustomDetectionRuleAssociation = "AWS::GuardDuty::CustomDetectionRuleAssociation";
        public const string Detector = "AWS::GuardDuty::Detector";
        public const string Filter = "AWS::GuardDuty::Filter";
        public const string IPSet = "AWS::GuardDuty::IPSet";
        public const string MalwareProtectionPlan = "AWS::GuardDuty::MalwareProtectionPlan";
        public const string Master = "AWS::GuardDuty::Master";
        public const string Member = "AWS::GuardDuty::Member";
        public const string PublishingDestination = "AWS::GuardDuty::PublishingDestination";
        public const string ThreatEntitySet = "AWS::GuardDuty::ThreatEntitySet";
        public const string ThreatIntelSet = "AWS::GuardDuty::ThreatIntelSet";
        public const string TrustedEntitySet = "AWS::GuardDuty::TrustedEntitySet";
    }
    public class HealthAgent
    {
        public const string Domain = "AWS::HealthAgent::Domain";
        public const string Subscription = "AWS::HealthAgent::Subscription";
    }
    public class HealthImaging
    {
        public const string Datastore = "AWS::HealthImaging::Datastore";
    }
    public class HealthLake
    {
        public const string DataTransformationProfile = "AWS::HealthLake::DataTransformationProfile";
        public const string FHIRDatastore = "AWS::HealthLake::FHIRDatastore";
    }
    public class IAM
    {
        public const string AccessKey = "AWS::IAM::AccessKey";
        public const string Group = "AWS::IAM::Group";
        public const string GroupPolicy = "AWS::IAM::GroupPolicy";
        public const string InstanceProfile = "AWS::IAM::InstanceProfile";
        public const string ManagedPolicy = "AWS::IAM::ManagedPolicy";
        public const string OIDCProvider = "AWS::IAM::OIDCProvider";
        public const string Policy = "AWS::IAM::Policy";
        public const string Role = "AWS::IAM::Role";
        public const string RolePolicy = "AWS::IAM::RolePolicy";
        public const string SAMLProvider = "AWS::IAM::SAMLProvider";
        public const string ServerCertificate = "AWS::IAM::ServerCertificate";
        public const string ServiceLinkedRole = "AWS::IAM::ServiceLinkedRole";
        public const string User = "AWS::IAM::User";
        public const string UserPolicy = "AWS::IAM::UserPolicy";
        public const string UserToGroupAddition = "AWS::IAM::UserToGroupAddition";
        public const string VirtualMFADevice = "AWS::IAM::VirtualMFADevice";
        public const string WorkloadIdentityProvider = "AWS::IAM::WorkloadIdentityProvider";
        public const string WorkloadIdentityTemplate = "AWS::IAM::WorkloadIdentityTemplate";
    }
    public class IVS
    {
        public const string AdConfiguration = "AWS::IVS::AdConfiguration";
        public const string Channel = "AWS::IVS::Channel";
        public const string Composition = "AWS::IVS::Composition";
        public const string EncoderConfiguration = "AWS::IVS::EncoderConfiguration";
        public const string IngestConfiguration = "AWS::IVS::IngestConfiguration";
        public const string PlaybackKeyPair = "AWS::IVS::PlaybackKeyPair";
        public const string PlaybackRestrictionPolicy = "AWS::IVS::PlaybackRestrictionPolicy";
        public const string PublicKey = "AWS::IVS::PublicKey";
        public const string RecordingConfiguration = "AWS::IVS::RecordingConfiguration";
        public const string Stage = "AWS::IVS::Stage";
        public const string StorageConfiguration = "AWS::IVS::StorageConfiguration";
        public const string StreamKey = "AWS::IVS::StreamKey";
    }
    public class IVSChat
    {
        public const string LoggingConfiguration = "AWS::IVSChat::LoggingConfiguration";
        public const string Room = "AWS::IVSChat::Room";
    }
    public class IdentityStore
    {
        public const string AllGroupMemberships = "AWS::IdentityStore::AllGroupMemberships";
        public const string Group = "AWS::IdentityStore::Group";
        public const string GroupMembership = "AWS::IdentityStore::GroupMembership";
        public const string User = "AWS::IdentityStore::User";
    }
    public class ImageBuilder
    {
        public const string AllImageBuildVersions = "AWS::ImageBuilder::AllImageBuildVersions";
        public const string AllWorkflowBuildVersions = "AWS::ImageBuilder::AllWorkflowBuildVersions";
        public const string Component = "AWS::ImageBuilder::Component";
        public const string ContainerRecipe = "AWS::ImageBuilder::ContainerRecipe";
        public const string DistributionConfiguration = "AWS::ImageBuilder::DistributionConfiguration";
        public const string Image = "AWS::ImageBuilder::Image";
        public const string ImagePipeline = "AWS::ImageBuilder::ImagePipeline";
        public const string ImageRecipe = "AWS::ImageBuilder::ImageRecipe";
        public const string InfrastructureConfiguration = "AWS::ImageBuilder::InfrastructureConfiguration";
        public const string LifecycleExecution = "AWS::ImageBuilder::LifecycleExecution";
        public const string LifecyclePolicy = "AWS::ImageBuilder::LifecyclePolicy";
        public const string Workflow = "AWS::ImageBuilder::Workflow";
        public const string WorkflowExecution = "AWS::ImageBuilder::WorkflowExecution";
        public const string WorkflowStepExecution = "AWS::ImageBuilder::WorkflowStepExecution";
    }
    public class Inspector
    {
        public const string AssessmentTarget = "AWS::Inspector::AssessmentTarget";
        public const string AssessmentTemplate = "AWS::Inspector::AssessmentTemplate";
        public const string ResourceGroup = "AWS::Inspector::ResourceGroup";
    }
    public class InspectorV2
    {
        public const string CisScanConfiguration = "AWS::InspectorV2::CisScanConfiguration";
        public const string CodeSecurityIntegration = "AWS::InspectorV2::CodeSecurityIntegration";
        public const string CodeSecurityScanConfiguration = "AWS::InspectorV2::CodeSecurityScanConfiguration";
        public const string Connector = "AWS::InspectorV2::Connector";
        public const string Filter = "AWS::InspectorV2::Filter";
    }
    public class Interconnect
    {
        public const string Connection = "AWS::Interconnect::Connection";
    }
    public class InternetMonitor
    {
        public const string InternetEvent = "AWS::InternetMonitor::InternetEvent";
        public const string Monitor = "AWS::InternetMonitor::Monitor";
    }
    public class Invoicing
    {
        public const string InvoiceUnit = "AWS::Invoicing::InvoiceUnit";
        public const string ProcurementPortalPreference = "AWS::Invoicing::ProcurementPortalPreference";
    }
    public class IoT
    {
        public const string AccountAuditConfiguration = "AWS::IoT::AccountAuditConfiguration";
        public const string Authorizer = "AWS::IoT::Authorizer";
        public const string BillingGroup = "AWS::IoT::BillingGroup";
        public const string CACertificate = "AWS::IoT::CACertificate";
        public const string Certificate = "AWS::IoT::Certificate";
        public const string CertificateProvider = "AWS::IoT::CertificateProvider";
        public const string Command = "AWS::IoT::Command";
        public const string CustomMetric = "AWS::IoT::CustomMetric";
        public const string Dimension = "AWS::IoT::Dimension";
        public const string DomainConfiguration = "AWS::IoT::DomainConfiguration";
        public const string EncryptionConfiguration = "AWS::IoT::EncryptionConfiguration";
        public const string FleetMetric = "AWS::IoT::FleetMetric";
        public const string Index = "AWS::IoT::Index";
        public const string Job = "AWS::IoT::Job";
        public const string JobTemplate = "AWS::IoT::JobTemplate";
        public const string Logging = "AWS::IoT::Logging";
        public const string MitigationAction = "AWS::IoT::MitigationAction";
        public const string OTAUpdate = "AWS::IoT::OTAUpdate";
        public const string Policy = "AWS::IoT::Policy";
        public const string PolicyPrincipalAttachment = "AWS::IoT::PolicyPrincipalAttachment";
        public const string ProvisioningTemplate = "AWS::IoT::ProvisioningTemplate";
        public const string ResourceSpecificLogging = "AWS::IoT::ResourceSpecificLogging";
        public const string RoleAlias = "AWS::IoT::RoleAlias";
        public const string ScheduledAudit = "AWS::IoT::ScheduledAudit";
        public const string SecurityProfile = "AWS::IoT::SecurityProfile";
        public const string SoftwarePackage = "AWS::IoT::SoftwarePackage";
        public const string SoftwarePackageVersion = "AWS::IoT::SoftwarePackageVersion";
        public const string Stream = "AWS::IoT::Stream";
        public const string Thing = "AWS::IoT::Thing";
        public const string ThingGroup = "AWS::IoT::ThingGroup";
        public const string ThingPrincipalAttachment = "AWS::IoT::ThingPrincipalAttachment";
        public const string ThingType = "AWS::IoT::ThingType";
        public const string TopicRule = "AWS::IoT::TopicRule";
        public const string TopicRuleDestination = "AWS::IoT::TopicRuleDestination";
    }
    public class IoTAnalytics
    {
        public const string Channel = "AWS::IoTAnalytics::Channel";
        public const string Dataset = "AWS::IoTAnalytics::Dataset";
        public const string Datastore = "AWS::IoTAnalytics::Datastore";
        public const string Pipeline = "AWS::IoTAnalytics::Pipeline";
    }
    public class IoTCoreDeviceAdvisor
    {
        public const string SuiteDefinition = "AWS::IoTCoreDeviceAdvisor::SuiteDefinition";
    }
    public class IoTDeviceAdvisor
    {
        public const string SuiteRun = "AWS::IoTDeviceAdvisor::SuiteRun";
    }
    public class IoTFleetWise
    {
        public const string Campaign = "AWS::IoTFleetWise::Campaign";
        public const string DecoderManifest = "AWS::IoTFleetWise::DecoderManifest";
        public const string Fleet = "AWS::IoTFleetWise::Fleet";
        public const string ModelManifest = "AWS::IoTFleetWise::ModelManifest";
        public const string SignalCatalog = "AWS::IoTFleetWise::SignalCatalog";
        public const string StateTemplate = "AWS::IoTFleetWise::StateTemplate";
        public const string Vehicle = "AWS::IoTFleetWise::Vehicle";
    }
    public class IoTSecureTunneling
    {
        public const string Tunnel = "AWS::IoTSecureTunneling::Tunnel";
    }
    public class IoTSiteWise
    {
        public const string AccessPolicy = "AWS::IoTSiteWise::AccessPolicy";
        public const string Application = "AWS::IoTSiteWise::Application";
        public const string Asset = "AWS::IoTSiteWise::Asset";
        public const string AssetModel = "AWS::IoTSiteWise::AssetModel";
        public const string ComputationModel = "AWS::IoTSiteWise::ComputationModel";
        public const string Dashboard = "AWS::IoTSiteWise::Dashboard";
        public const string Dataset = "AWS::IoTSiteWise::Dataset";
        public const string Gateway = "AWS::IoTSiteWise::Gateway";
        public const string Pipeline = "AWS::IoTSiteWise::Pipeline";
        public const string Portal = "AWS::IoTSiteWise::Portal";
        public const string Project = "AWS::IoTSiteWise::Project";
        public const string Task = "AWS::IoTSiteWise::Task";
        public const string TimeSeries = "AWS::IoTSiteWise::TimeSeries";
        public const string Workspace = "AWS::IoTSiteWise::Workspace";
    }
    public class IoTThingsGraph
    {
        public const string FlowTemplate = "AWS::IoTThingsGraph::FlowTemplate";
    }
    public class IoTTwinMaker
    {
        public const string ComponentType = "AWS::IoTTwinMaker::ComponentType";
        public const string Entity = "AWS::IoTTwinMaker::Entity";
        public const string MetadataTransferJob = "AWS::IoTTwinMaker::MetadataTransferJob";
        public const string Scene = "AWS::IoTTwinMaker::Scene";
        public const string SyncJob = "AWS::IoTTwinMaker::SyncJob";
        public const string Workspace = "AWS::IoTTwinMaker::Workspace";
    }
    public class IoTWireless
    {
        public const string Destination = "AWS::IoTWireless::Destination";
        public const string DeviceProfile = "AWS::IoTWireless::DeviceProfile";
        public const string FuotaTask = "AWS::IoTWireless::FuotaTask";
        public const string MulticastGroup = "AWS::IoTWireless::MulticastGroup";
        public const string NetworkAnalyzerConfiguration = "AWS::IoTWireless::NetworkAnalyzerConfiguration";
        public const string PartnerAccount = "AWS::IoTWireless::PartnerAccount";
        public const string ServiceProfile = "AWS::IoTWireless::ServiceProfile";
        public const string TaskDefinition = "AWS::IoTWireless::TaskDefinition";
        public const string WirelessDevice = "AWS::IoTWireless::WirelessDevice";
        public const string WirelessDeviceImportTask = "AWS::IoTWireless::WirelessDeviceImportTask";
        public const string WirelessGateway = "AWS::IoTWireless::WirelessGateway";
    }
    public class KMS
    {
        public const string Alias = "AWS::KMS::Alias";
        public const string Key = "AWS::KMS::Key";
        public const string ReplicaKey = "AWS::KMS::ReplicaKey";
    }
    public class KafkaConnect
    {
        public const string Connector = "AWS::KafkaConnect::Connector";
        public const string ConnectorOperation = "AWS::KafkaConnect::ConnectorOperation";
        public const string CustomPlugin = "AWS::KafkaConnect::CustomPlugin";
        public const string WorkerConfiguration = "AWS::KafkaConnect::WorkerConfiguration";
    }
    public class Kendra
    {
        public const string DataSource = "AWS::Kendra::DataSource";
        public const string Faq = "AWS::Kendra::Faq";
        public const string FeaturedResultsSet = "AWS::Kendra::FeaturedResultsSet";
        public const string Index = "AWS::Kendra::Index";
        public const string QuerySuggestionsBlockList = "AWS::Kendra::QuerySuggestionsBlockList";
        public const string Thesaurus = "AWS::Kendra::Thesaurus";
    }
    public class KendraRanking
    {
        public const string ExecutionPlan = "AWS::KendraRanking::ExecutionPlan";
    }
    public class Kinesis
    {
        public const string Channel = "AWS::Kinesis::Channel";
        public const string Queue = "AWS::Kinesis::Queue";
        public const string ResourcePolicy = "AWS::Kinesis::ResourcePolicy";
        public const string Stream = "AWS::Kinesis::Stream";
        public const string StreamConsumer = "AWS::Kinesis::StreamConsumer";
    }
    public class KinesisAnalytics
    {
        public const string Application = "AWS::KinesisAnalytics::Application";
        public const string ApplicationOutput = "AWS::KinesisAnalytics::ApplicationOutput";
        public const string ApplicationReferenceDataSource = "AWS::KinesisAnalytics::ApplicationReferenceDataSource";
    }
    public class KinesisAnalyticsV2
    {
        public const string Application = "AWS::KinesisAnalyticsV2::Application";
        public const string ApplicationCloudWatchLoggingOption = "AWS::KinesisAnalyticsV2::ApplicationCloudWatchLoggingOption";
        public const string ApplicationOutput = "AWS::KinesisAnalyticsV2::ApplicationOutput";
        public const string ApplicationReferenceDataSource = "AWS::KinesisAnalyticsV2::ApplicationReferenceDataSource";
        public const string Snapshot = "AWS::KinesisAnalyticsV2::Snapshot";
    }
    public class KinesisFirehose
    {
        public const string DeliveryStream = "AWS::KinesisFirehose::DeliveryStream";
    }
    public class KinesisVideo
    {
        public const string SignalingChannel = "AWS::KinesisVideo::SignalingChannel";
        public const string Stream = "AWS::KinesisVideo::Stream";
    }
    public class LakeFormation
    {
        public const string DataCellsFilter = "AWS::LakeFormation::DataCellsFilter";
        public const string DataLakeSettings = "AWS::LakeFormation::DataLakeSettings";
        public const string Permissions = "AWS::LakeFormation::Permissions";
        public const string PrincipalPermissions = "AWS::LakeFormation::PrincipalPermissions";
        public const string Resource = "AWS::LakeFormation::Resource";
        public const string Tag = "AWS::LakeFormation::Tag";
        public const string TagAssociation = "AWS::LakeFormation::TagAssociation";
    }
    public class Lambda
    {
        public const string Alias = "AWS::Lambda::Alias";
        public const string CapacityProvider = "AWS::Lambda::CapacityProvider";
        public const string CodeSigningConfig = "AWS::Lambda::CodeSigningConfig";
        public const string DurableExecution = "AWS::Lambda::DurableExecution";
        public const string EventInvokeConfig = "AWS::Lambda::EventInvokeConfig";
        public const string EventSourceMapping = "AWS::Lambda::EventSourceMapping";
        public const string Function = "AWS::Lambda::Function";
        public const string Layer = "AWS::Lambda::Layer";
        public const string LayerVersion = "AWS::Lambda::LayerVersion";
        public const string LayerVersionPermission = "AWS::Lambda::LayerVersionPermission";
        public const string MicrovmImage = "AWS::Lambda::MicrovmImage";
        public const string NetworkConnector = "AWS::Lambda::NetworkConnector";
        public const string Permission = "AWS::Lambda::Permission";
        public const string ResourcePolicy = "AWS::Lambda::ResourcePolicy";
        public const string Runtime = "AWS::Lambda::Runtime";
        public const string RuntimeAlias = "AWS::Lambda::RuntimeAlias";
        public const string RuntimeVersion = "AWS::Lambda::RuntimeVersion";
        public const string Url = "AWS::Lambda::Url";
        public const string Version = "AWS::Lambda::Version";
        public const string WebFunction = "AWS::Lambda::WebFunction";
        public const string WebFunctionEndpoint = "AWS::Lambda::WebFunctionEndpoint";
        public const string WebFunctionRevision = "AWS::Lambda::WebFunctionRevision";
    }
    public class LaunchWizard
    {
        public const string Deployment = "AWS::LaunchWizard::Deployment";
    }
    public class Lex
    {
        public const string Bot = "AWS::Lex::Bot";
        public const string BotAlias = "AWS::Lex::BotAlias";
        public const string BotVersion = "AWS::Lex::BotVersion";
        public const string ResourcePolicy = "AWS::Lex::ResourcePolicy";
    }
    public class LicenseManager
    {
        public const string Grant = "AWS::LicenseManager::Grant";
        public const string License = "AWS::LicenseManager::License";
        public const string LicenseAssetGroup = "AWS::LicenseManager::LicenseAssetGroup";
        public const string LicenseAssetRuleSet = "AWS::LicenseManager::LicenseAssetRuleSet";
        public const string LicenseConfiguration = "AWS::LicenseManager::LicenseConfiguration";
        public const string ReportGenerator = "AWS::LicenseManager::ReportGenerator";
    }
    public class LicenseManagerLinuxSubscriptions
    {
        public const string SubscriptionProvider = "AWS::LicenseManagerLinuxSubscriptions::SubscriptionProvider";
    }
    public class Lightsail
    {
        public const string Alarm = "AWS::Lightsail::Alarm";
        public const string Bucket = "AWS::Lightsail::Bucket";
        public const string Certificate = "AWS::Lightsail::Certificate";
        public const string ContactMethod = "AWS::Lightsail::ContactMethod";
        public const string Container = "AWS::Lightsail::Container";
        public const string Database = "AWS::Lightsail::Database";
        public const string DatabaseSnapshot = "AWS::Lightsail::DatabaseSnapshot";
        public const string Disk = "AWS::Lightsail::Disk";
        public const string DiskSnapshot = "AWS::Lightsail::DiskSnapshot";
        public const string Distribution = "AWS::Lightsail::Distribution";
        public const string Domain = "AWS::Lightsail::Domain";
        public const string ExportSnapshotRecord = "AWS::Lightsail::ExportSnapshotRecord";
        public const string Instance = "AWS::Lightsail::Instance";
        public const string InstanceSnapshot = "AWS::Lightsail::InstanceSnapshot";
        public const string KeyPair = "AWS::Lightsail::KeyPair";
        public const string LoadBalancer = "AWS::Lightsail::LoadBalancer";
        public const string LoadBalancerTlsCertificate = "AWS::Lightsail::LoadBalancerTlsCertificate";
        public const string StaticIp = "AWS::Lightsail::StaticIp";
    }
    public class Location
    {
        public const string APIKey = "AWS::Location::APIKey";
        public const string GeofenceCollection = "AWS::Location::GeofenceCollection";
        public const string Job = "AWS::Location::Job";
        public const string Map = "AWS::Location::Map";
        public const string PlaceIndex = "AWS::Location::PlaceIndex";
        public const string RouteCalculator = "AWS::Location::RouteCalculator";
        public const string Tracker = "AWS::Location::Tracker";
        public const string TrackerConsumer = "AWS::Location::TrackerConsumer";
    }
    public class Logs
    {
        public const string AccountPolicy = "AWS::Logs::AccountPolicy";
        public const string Delivery = "AWS::Logs::Delivery";
        public const string DeliveryDestination = "AWS::Logs::DeliveryDestination";
        public const string DeliverySource = "AWS::Logs::DeliverySource";
        public const string Destination = "AWS::Logs::Destination";
        public const string Integration = "AWS::Logs::Integration";
        public const string LogAnomalyDetector = "AWS::Logs::LogAnomalyDetector";
        public const string LogGroup = "AWS::Logs::LogGroup";
        public const string LogStream = "AWS::Logs::LogStream";
        public const string MetricFilter = "AWS::Logs::MetricFilter";
        public const string QueryDefinition = "AWS::Logs::QueryDefinition";
        public const string ResourcePolicy = "AWS::Logs::ResourcePolicy";
        public const string ScheduledQuery = "AWS::Logs::ScheduledQuery";
        public const string StorageTierPolicy = "AWS::Logs::StorageTierPolicy";
        public const string SubscriptionFilter = "AWS::Logs::SubscriptionFilter";
        public const string Transformer = "AWS::Logs::Transformer";
    }
    public class LookoutEquipment
    {
        public const string InferenceScheduler = "AWS::LookoutEquipment::InferenceScheduler";
    }
    public class M2
    {
        public const string Application = "AWS::M2::Application";
        public const string Deployment = "AWS::M2::Deployment";
        public const string Environment = "AWS::M2::Environment";
    }
    public class MGN
    {
        public const string Application = "AWS::MGN::Application";
        public const string Connector = "AWS::MGN::Connector";
        public const string Export = "AWS::MGN::Export";
        public const string Import = "AWS::MGN::Import";
        public const string Job = "AWS::MGN::Job";
        public const string LaunchConfigurationTemplate = "AWS::MGN::LaunchConfigurationTemplate";
        public const string NetworkMigrationDefinition = "AWS::MGN::NetworkMigrationDefinition";
        public const string ReplicationConfigurationTemplate = "AWS::MGN::ReplicationConfigurationTemplate";
        public const string SourceServer = "AWS::MGN::SourceServer";
        public const string Wave = "AWS::MGN::Wave";
    }
    public class MPA
    {
        public const string ApprovalTeam = "AWS::MPA::ApprovalTeam";
        public const string IdentitySource = "AWS::MPA::IdentitySource";
    }
    public class MSK
    {
        public const string BatchScramSecret = "AWS::MSK::BatchScramSecret";
        public const string Channel = "AWS::MSK::Channel";
        public const string Cluster = "AWS::MSK::Cluster";
        public const string ClusterPolicy = "AWS::MSK::ClusterPolicy";
        public const string Configuration = "AWS::MSK::Configuration";
        public const string Replicator = "AWS::MSK::Replicator";
        public const string ServerlessCluster = "AWS::MSK::ServerlessCluster";
        public const string Topic = "AWS::MSK::Topic";
        public const string VpcConnection = "AWS::MSK::VpcConnection";
    }
    public class MWAA
    {
        public const string Environment = "AWS::MWAA::Environment";
    }
    public class MWAAServerless
    {
        public const string Workflow = "AWS::MWAAServerless::Workflow";
    }
    public class Macie2
    {
        public const string ClassificationJob = "AWS::Macie2::ClassificationJob";
    }
    public class Macie
    {
        public const string AllowList = "AWS::Macie::AllowList";
        public const string CustomDataIdentifier = "AWS::Macie::CustomDataIdentifier";
        public const string FindingsFilter = "AWS::Macie::FindingsFilter";
        public const string Member = "AWS::Macie::Member";
        public const string Session = "AWS::Macie::Session";
    }
    public class ManagedBlockchain
    {
        public const string Accessor = "AWS::ManagedBlockchain::Accessor";
        public const string Member = "AWS::ManagedBlockchain::Member";
        public const string Node = "AWS::ManagedBlockchain::Node";
    }
    public class MediaConnect
    {
        public const string Bridge = "AWS::MediaConnect::Bridge";
        public const string BridgeOutput = "AWS::MediaConnect::BridgeOutput";
        public const string BridgeSource = "AWS::MediaConnect::BridgeSource";
        public const string DestinationEndpoint = "AWS::MediaConnect::DestinationEndpoint";
        public const string Flow = "AWS::MediaConnect::Flow";
        public const string FlowEntitlement = "AWS::MediaConnect::FlowEntitlement";
        public const string FlowMediaStream = "AWS::MediaConnect::FlowMediaStream";
        public const string FlowOutput = "AWS::MediaConnect::FlowOutput";
        public const string FlowSource = "AWS::MediaConnect::FlowSource";
        public const string FlowVpcInterface = "AWS::MediaConnect::FlowVpcInterface";
        public const string Gateway = "AWS::MediaConnect::Gateway";
        public const string Offering = "AWS::MediaConnect::Offering";
        public const string Reservation = "AWS::MediaConnect::Reservation";
        public const string RouterInput = "AWS::MediaConnect::RouterInput";
        public const string RouterNetworkInterface = "AWS::MediaConnect::RouterNetworkInterface";
        public const string RouterOutput = "AWS::MediaConnect::RouterOutput";
        public const string SourceEndpoint = "AWS::MediaConnect::SourceEndpoint";
    }
    public class MediaConvert
    {
        public const string CertificateAssociation = "AWS::MediaConvert::CertificateAssociation";
        public const string Job = "AWS::MediaConvert::Job";
        public const string JobTemplate = "AWS::MediaConvert::JobTemplate";
        public const string Preset = "AWS::MediaConvert::Preset";
        public const string Queue = "AWS::MediaConvert::Queue";
    }
    public class MediaLive
    {
        public const string Channel = "AWS::MediaLive::Channel";
        public const string ChannelPlacementGroup = "AWS::MediaLive::ChannelPlacementGroup";
        public const string CloudWatchAlarmTemplate = "AWS::MediaLive::CloudWatchAlarmTemplate";
        public const string CloudWatchAlarmTemplateGroup = "AWS::MediaLive::CloudWatchAlarmTemplateGroup";
        public const string Cluster = "AWS::MediaLive::Cluster";
        public const string EventBridgeRuleTemplate = "AWS::MediaLive::EventBridgeRuleTemplate";
        public const string EventBridgeRuleTemplateGroup = "AWS::MediaLive::EventBridgeRuleTemplateGroup";
        public const string Input = "AWS::MediaLive::Input";
        public const string InputDevice = "AWS::MediaLive::InputDevice";
        public const string InputSecurityGroup = "AWS::MediaLive::InputSecurityGroup";
        public const string Multiplex = "AWS::MediaLive::Multiplex";
        public const string Multiplexprogram = "AWS::MediaLive::Multiplexprogram";
        public const string Network = "AWS::MediaLive::Network";
        public const string Node = "AWS::MediaLive::Node";
        public const string Offering = "AWS::MediaLive::Offering";
        public const string Reservation = "AWS::MediaLive::Reservation";
        public const string SdiSource = "AWS::MediaLive::SdiSource";
        public const string SignalMap = "AWS::MediaLive::SignalMap";
    }
    public class MediaPackage
    {
        public const string Asset = "AWS::MediaPackage::Asset";
        public const string Channel = "AWS::MediaPackage::Channel";
        public const string HarvestJob = "AWS::MediaPackage::HarvestJob";
        public const string OriginEndpoint = "AWS::MediaPackage::OriginEndpoint";
        public const string PackagingConfiguration = "AWS::MediaPackage::PackagingConfiguration";
        public const string PackagingGroup = "AWS::MediaPackage::PackagingGroup";
    }
    public class MediaPackageV2
    {
        public const string Channel = "AWS::MediaPackageV2::Channel";
        public const string ChannelGroup = "AWS::MediaPackageV2::ChannelGroup";
        public const string ChannelPolicy = "AWS::MediaPackageV2::ChannelPolicy";
        public const string HarvestJob = "AWS::MediaPackageV2::HarvestJob";
        public const string OriginEndpoint = "AWS::MediaPackageV2::OriginEndpoint";
        public const string OriginEndpointPolicy = "AWS::MediaPackageV2::OriginEndpointPolicy";
    }
    public class MediaStore
    {
        public const string Container = "AWS::MediaStore::Container";
    }
    public class MediaTailor
    {
        public const string Channel = "AWS::MediaTailor::Channel";
        public const string ChannelPolicy = "AWS::MediaTailor::ChannelPolicy";
        public const string Function = "AWS::MediaTailor::Function";
        public const string LiveSource = "AWS::MediaTailor::LiveSource";
        public const string PlaybackConfiguration = "AWS::MediaTailor::PlaybackConfiguration";
        public const string PrefetchSchedule = "AWS::MediaTailor::PrefetchSchedule";
        public const string Program = "AWS::MediaTailor::Program";
        public const string SourceLocation = "AWS::MediaTailor::SourceLocation";
        public const string VodSource = "AWS::MediaTailor::VodSource";
    }
    public class MedicalImaging
    {
        public const string ImageSet = "AWS::MedicalImaging::ImageSet";
    }
    public class MemoryDB
    {
        public const string ACL = "AWS::MemoryDB::ACL";
        public const string Cluster = "AWS::MemoryDB::Cluster";
        public const string MultiRegionCluster = "AWS::MemoryDB::MultiRegionCluster";
        public const string MultiRegionParameterGroup = "AWS::MemoryDB::MultiRegionParameterGroup";
        public const string ParameterGroup = "AWS::MemoryDB::ParameterGroup";
        public const string ReservedNode = "AWS::MemoryDB::ReservedNode";
        public const string Snapshot = "AWS::MemoryDB::Snapshot";
        public const string SubnetGroup = "AWS::MemoryDB::SubnetGroup";
        public const string User = "AWS::MemoryDB::User";
    }
    public class Neptune
    {
        public const string DBCluster = "AWS::Neptune::DBCluster";
        public const string DBClusterParameterGroup = "AWS::Neptune::DBClusterParameterGroup";
        public const string DBInstance = "AWS::Neptune::DBInstance";
        public const string DBParameterGroup = "AWS::Neptune::DBParameterGroup";
        public const string DBSubnetGroup = "AWS::Neptune::DBSubnetGroup";
        public const string EventSubscription = "AWS::Neptune::EventSubscription";
        public const string GlobalCluster = "AWS::Neptune::GlobalCluster";
    }
    public class NeptuneGraph
    {
        public const string ExportTask = "AWS::NeptuneGraph::ExportTask";
        public const string Graph = "AWS::NeptuneGraph::Graph";
        public const string GraphSnapshot = "AWS::NeptuneGraph::GraphSnapshot";
        public const string ImportTask = "AWS::NeptuneGraph::ImportTask";
        public const string PrivateGraphEndpoint = "AWS::NeptuneGraph::PrivateGraphEndpoint";
    }
    public class NetworkFirewall
    {
        public const string ContainerAssociation = "AWS::NetworkFirewall::ContainerAssociation";
        public const string Firewall = "AWS::NetworkFirewall::Firewall";
        public const string FirewallPolicy = "AWS::NetworkFirewall::FirewallPolicy";
        public const string LoggingConfiguration = "AWS::NetworkFirewall::LoggingConfiguration";
        public const string RuleGroup = "AWS::NetworkFirewall::RuleGroup";
        public const string TLSInspectionConfiguration = "AWS::NetworkFirewall::TLSInspectionConfiguration";
        public const string VpcEndpointAssociation = "AWS::NetworkFirewall::VpcEndpointAssociation";
    }
    public class NetworkFlowMonitor
    {
        public const string Monitor = "AWS::NetworkFlowMonitor::Monitor";
        public const string PerformanceMonitor = "AWS::NetworkFlowMonitor::PerformanceMonitor";
        public const string Scope = "AWS::NetworkFlowMonitor::Scope";
    }
    public class NetworkManager
    {
        public const string ConnectAttachment = "AWS::NetworkManager::ConnectAttachment";
        public const string ConnectPeer = "AWS::NetworkManager::ConnectPeer";
        public const string Connection = "AWS::NetworkManager::Connection";
        public const string ContextStore = "AWS::NetworkManager::ContextStore";
        public const string ContextStoreAssociation = "AWS::NetworkManager::ContextStoreAssociation";
        public const string CoreNetwork = "AWS::NetworkManager::CoreNetwork";
        public const string CoreNetworkPrefixListAssociation = "AWS::NetworkManager::CoreNetworkPrefixListAssociation";
        public const string CustomerGatewayAssociation = "AWS::NetworkManager::CustomerGatewayAssociation";
        public const string Device = "AWS::NetworkManager::Device";
        public const string DirectConnectGatewayAttachment = "AWS::NetworkManager::DirectConnectGatewayAttachment";
        public const string GlobalNetwork = "AWS::NetworkManager::GlobalNetwork";
        public const string Link = "AWS::NetworkManager::Link";
        public const string LinkAssociation = "AWS::NetworkManager::LinkAssociation";
        public const string Site = "AWS::NetworkManager::Site";
        public const string SiteToSiteVpnAttachment = "AWS::NetworkManager::SiteToSiteVpnAttachment";
        public const string SseConnect = "AWS::NetworkManager::SseConnect";
        public const string SseConnectTransitGatewayAttachment = "AWS::NetworkManager::SseConnectTransitGatewayAttachment";
        public const string TransitGatewayPeering = "AWS::NetworkManager::TransitGatewayPeering";
        public const string TransitGatewayRegistration = "AWS::NetworkManager::TransitGatewayRegistration";
        public const string TransitGatewayRouteTableAttachment = "AWS::NetworkManager::TransitGatewayRouteTableAttachment";
        public const string VpcAttachment = "AWS::NetworkManager::VpcAttachment";
    }
    public class NetworkMonitor
    {
        public const string Monitor = "AWS::NetworkMonitor::Monitor";
        public const string Probe = "AWS::NetworkMonitor::Probe";
    }
    public class NetworkSecurityManager
    {
        public const string Deployment = "AWS::NetworkSecurityManager::Deployment";
        public const string Policy = "AWS::NetworkSecurityManager::Policy";
        public const string Rule = "AWS::NetworkSecurityManager::Rule";
        public const string Scope = "AWS::NetworkSecurityManager::Scope";
        public const string Template = "AWS::NetworkSecurityManager::Template";
    }
    public class Notifications
    {
        public const string ChannelAssociation = "AWS::Notifications::ChannelAssociation";
        public const string EventRule = "AWS::Notifications::EventRule";
        public const string ManagedNotificationAccountContactAssociation = "AWS::Notifications::ManagedNotificationAccountContactAssociation";
        public const string ManagedNotificationAdditionalChannelAssociation = "AWS::Notifications::ManagedNotificationAdditionalChannelAssociation";
        public const string NotificationConfiguration = "AWS::Notifications::NotificationConfiguration";
        public const string NotificationHub = "AWS::Notifications::NotificationHub";
        public const string OrganizationalUnitAssociation = "AWS::Notifications::OrganizationalUnitAssociation";
    }
    public class NotificationsContacts
    {
        public const string EmailContact = "AWS::NotificationsContacts::EmailContact";
    }
    public class NovaAct
    {
        public const string WorkflowDefinition = "AWS::NovaAct::WorkflowDefinition";
        public const string WorkflowRun = "AWS::NovaAct::WorkflowRun";
    }
    public class ODB
    {
        public const string AutonomousDatabase = "AWS::ODB::AutonomousDatabase";
        public const string AutonomousDatabaseBackup = "AWS::ODB::AutonomousDatabaseBackup";
        public const string CloudAutonomousVmCluster = "AWS::ODB::CloudAutonomousVmCluster";
        public const string CloudExadataInfrastructure = "AWS::ODB::CloudExadataInfrastructure";
        public const string CloudVmCluster = "AWS::ODB::CloudVmCluster";
        public const string OdbNetwork = "AWS::ODB::OdbNetwork";
        public const string OdbPeeringConnection = "AWS::ODB::OdbPeeringConnection";
    }
    public class OSIS
    {
        public const string Pipeline = "AWS::OSIS::Pipeline";
        public const string PipelineBlueprint = "AWS::OSIS::PipelineBlueprint";
        public const string PipelineEndpoint = "AWS::OSIS::PipelineEndpoint";
    }
    public class Oam
    {
        public const string Link = "AWS::Oam::Link";
        public const string Sink = "AWS::Oam::Sink";
    }
    public class ObservabilityAdmin
    {
        public const string Connector = "AWS::ObservabilityAdmin::Connector";
        public const string DatasetIntegration = "AWS::ObservabilityAdmin::DatasetIntegration";
        public const string OrganizationCentralizationRule = "AWS::ObservabilityAdmin::OrganizationCentralizationRule";
        public const string OrganizationTelemetryRule = "AWS::ObservabilityAdmin::OrganizationTelemetryRule";
        public const string S3TableIntegration = "AWS::ObservabilityAdmin::S3TableIntegration";
        public const string TelemetryEnrichment = "AWS::ObservabilityAdmin::TelemetryEnrichment";
        public const string TelemetryPipelines = "AWS::ObservabilityAdmin::TelemetryPipelines";
        public const string TelemetryRule = "AWS::ObservabilityAdmin::TelemetryRule";
    }
    public class Omics
    {
        public const string AnnotationStore = "AWS::Omics::AnnotationStore";
        public const string Configuration = "AWS::Omics::Configuration";
        public const string ReadSet = "AWS::Omics::ReadSet";
        public const string Reference = "AWS::Omics::Reference";
        public const string ReferenceStore = "AWS::Omics::ReferenceStore";
        public const string Run = "AWS::Omics::Run";
        public const string RunBatch = "AWS::Omics::RunBatch";
        public const string RunCache = "AWS::Omics::RunCache";
        public const string RunGroup = "AWS::Omics::RunGroup";
        public const string SequenceStore = "AWS::Omics::SequenceStore";
        public const string Task = "AWS::Omics::Task";
        public const string VariantStore = "AWS::Omics::VariantStore";
        public const string Workflow = "AWS::Omics::Workflow";
        public const string WorkflowVersion = "AWS::Omics::WorkflowVersion";
    }
    public class OpenSearch
    {
        public const string DataSource = "AWS::OpenSearch::DataSource";
    }
    public class OpenSearchMemory
    {
        public const string Space = "AWS::OpenSearchMemory::Space";
    }
    public class OpenSearchServerless
    {
        public const string AccessPolicy = "AWS::OpenSearchServerless::AccessPolicy";
        public const string Collection = "AWS::OpenSearchServerless::Collection";
        public const string CollectionGroup = "AWS::OpenSearchServerless::CollectionGroup";
        public const string CollectionIndex = "AWS::OpenSearchServerless::CollectionIndex";
        public const string Index = "AWS::OpenSearchServerless::Index";
        public const string LifecyclePolicy = "AWS::OpenSearchServerless::LifecyclePolicy";
        public const string SecurityConfig = "AWS::OpenSearchServerless::SecurityConfig";
        public const string SecurityPolicy = "AWS::OpenSearchServerless::SecurityPolicy";
        public const string VpcEndpoint = "AWS::OpenSearchServerless::VpcEndpoint";
    }
    public class OpenSearchService
    {
        public const string Application = "AWS::OpenSearchService::Application";
        public const string Domain = "AWS::OpenSearchService::Domain";
        public const string ReplicationPeer = "AWS::OpenSearchService::ReplicationPeer";
    }
    public class OpsWorks
    {
        public const string App = "AWS::OpsWorks::App";
        public const string ElasticLoadBalancerAttachment = "AWS::OpsWorks::ElasticLoadBalancerAttachment";
        public const string Instance = "AWS::OpsWorks::Instance";
        public const string Layer = "AWS::OpsWorks::Layer";
        public const string Stack = "AWS::OpsWorks::Stack";
        public const string UserProfile = "AWS::OpsWorks::UserProfile";
        public const string Volume = "AWS::OpsWorks::Volume";
    }
    public class Organizations
    {
        public const string Account = "AWS::Organizations::Account";
        public const string Organization = "AWS::Organizations::Organization";
        public const string OrganizationalUnit = "AWS::Organizations::OrganizationalUnit";
        public const string Policy = "AWS::Organizations::Policy";
        public const string ResourcePolicy = "AWS::Organizations::ResourcePolicy";
        public const string ResponsibilityTransfer = "AWS::Organizations::ResponsibilityTransfer";
        public const string Root = "AWS::Organizations::Root";
    }
    public class Outposts
    {
        public const string Outpost = "AWS::Outposts::Outpost";
        public const string Site = "AWS::Outposts::Site";
    }
    public class PCAConnectorAD
    {
        public const string Connector = "AWS::PCAConnectorAD::Connector";
        public const string DirectoryRegistration = "AWS::PCAConnectorAD::DirectoryRegistration";
        public const string ServicePrincipalName = "AWS::PCAConnectorAD::ServicePrincipalName";
        public const string Template = "AWS::PCAConnectorAD::Template";
        public const string TemplateGroupAccessControlEntry = "AWS::PCAConnectorAD::TemplateGroupAccessControlEntry";
    }
    public class PCAConnectorSCEP
    {
        public const string Challenge = "AWS::PCAConnectorSCEP::Challenge";
        public const string Connector = "AWS::PCAConnectorSCEP::Connector";
    }
    public class PCS
    {
        public const string Cluster = "AWS::PCS::Cluster";
        public const string ComputeNodeGroup = "AWS::PCS::ComputeNodeGroup";
        public const string Queue = "AWS::PCS::Queue";
    }
    public class PI
    {
        public const string PerfReports = "AWS::PI::PerfReports";
    }
    public class Panorama
    {
        public const string ApplicationInstance = "AWS::Panorama::ApplicationInstance";
        public const string Package = "AWS::Panorama::Package";
        public const string PackageVersion = "AWS::Panorama::PackageVersion";
    }
    public class PartnerCentral
    {
        public const string ConnectionPreferences = "AWS::PartnerCentral::ConnectionPreferences";
        public const string Partner = "AWS::PartnerCentral::Partner";
    }
    public class PaymentCryptography
    {
        public const string Alias = "AWS::PaymentCryptography::Alias";
        public const string Key = "AWS::PaymentCryptography::Key";
    }
    public class Personalize
    {
        public const string BatchInferenceJob = "AWS::Personalize::BatchInferenceJob";
        public const string BatchSegmentJob = "AWS::Personalize::BatchSegmentJob";
        public const string Campaign = "AWS::Personalize::Campaign";
        public const string DataDeletionJob = "AWS::Personalize::DataDeletionJob";
        public const string Dataset = "AWS::Personalize::Dataset";
        public const string DatasetExportJob = "AWS::Personalize::DatasetExportJob";
        public const string DatasetGroup = "AWS::Personalize::DatasetGroup";
        public const string DatasetImportJob = "AWS::Personalize::DatasetImportJob";
        public const string EventTracker = "AWS::Personalize::EventTracker";
        public const string Filter = "AWS::Personalize::Filter";
        public const string MetricAttribution = "AWS::Personalize::MetricAttribution";
        public const string Recipe = "AWS::Personalize::Recipe";
        public const string Recommender = "AWS::Personalize::Recommender";
        public const string Schema = "AWS::Personalize::Schema";
        public const string Solution = "AWS::Personalize::Solution";
    }
    public class Pinpoint
    {
        public const string ADMChannel = "AWS::Pinpoint::ADMChannel";
        public const string APNSChannel = "AWS::Pinpoint::APNSChannel";
        public const string APNSSandboxChannel = "AWS::Pinpoint::APNSSandboxChannel";
        public const string APNSVoipChannel = "AWS::Pinpoint::APNSVoipChannel";
        public const string APNSVoipSandboxChannel = "AWS::Pinpoint::APNSVoipSandboxChannel";
        public const string App = "AWS::Pinpoint::App";
        public const string ApplicationSettings = "AWS::Pinpoint::ApplicationSettings";
        public const string BaiduChannel = "AWS::Pinpoint::BaiduChannel";
        public const string Campaign = "AWS::Pinpoint::Campaign";
        public const string EmailChannel = "AWS::Pinpoint::EmailChannel";
        public const string EmailTemplate = "AWS::Pinpoint::EmailTemplate";
        public const string EventStream = "AWS::Pinpoint::EventStream";
        public const string GCMChannel = "AWS::Pinpoint::GCMChannel";
        public const string InAppTemplate = "AWS::Pinpoint::InAppTemplate";
        public const string PushTemplate = "AWS::Pinpoint::PushTemplate";
        public const string SMSChannel = "AWS::Pinpoint::SMSChannel";
        public const string Segment = "AWS::Pinpoint::Segment";
        public const string SmsTemplate = "AWS::Pinpoint::SmsTemplate";
        public const string VoiceChannel = "AWS::Pinpoint::VoiceChannel";
    }
    public class PinpointEmail
    {
        public const string ConfigurationSet = "AWS::PinpointEmail::ConfigurationSet";
        public const string ConfigurationSetEventDestination = "AWS::PinpointEmail::ConfigurationSetEventDestination";
        public const string DedicatedIpPool = "AWS::PinpointEmail::DedicatedIpPool";
        public const string Identity = "AWS::PinpointEmail::Identity";
    }
    public class Pipes
    {
        public const string Pipe = "AWS::Pipes::Pipe";
    }
    public class Polly
    {
        public const string Lexicon = "AWS::Polly::Lexicon";
    }
    public class PricingPlanManager
    {
        public const string Subscription = "AWS::PricingPlanManager::Subscription";
    }
    public class Proton
    {
        public const string EnvironmentAccountConnection = "AWS::Proton::EnvironmentAccountConnection";
        public const string EnvironmentTemplate = "AWS::Proton::EnvironmentTemplate";
        public const string ServiceTemplate = "AWS::Proton::ServiceTemplate";
    }
    public class QBusiness
    {
        public const string Application = "AWS::QBusiness::Application";
        public const string DataAccessor = "AWS::QBusiness::DataAccessor";
        public const string DataSource = "AWS::QBusiness::DataSource";
        public const string Index = "AWS::QBusiness::Index";
        public const string Permission = "AWS::QBusiness::Permission";
        public const string Plugin = "AWS::QBusiness::Plugin";
        public const string Retriever = "AWS::QBusiness::Retriever";
        public const string WebExperience = "AWS::QBusiness::WebExperience";
    }
    public class QLDB
    {
        public const string Ledger = "AWS::QLDB::Ledger";
        public const string Stream = "AWS::QLDB::Stream";
    }
    public class QuickSight
    {
        public const string ActionConnector = "AWS::QuickSight::ActionConnector";
        public const string Agent = "AWS::QuickSight::Agent";
        public const string Analysis = "AWS::QuickSight::Analysis";
        public const string ApprovalPolicy = "AWS::QuickSight::ApprovalPolicy";
        public const string AssetBundleExportJob = "AWS::QuickSight::AssetBundleExportJob";
        public const string AssetBundleImportJob = "AWS::QuickSight::AssetBundleImportJob";
        public const string Assignment = "AWS::QuickSight::Assignment";
        public const string Brand = "AWS::QuickSight::Brand";
        public const string CustomPermissions = "AWS::QuickSight::CustomPermissions";
        public const string Customization = "AWS::QuickSight::Customization";
        public const string DLPSetting = "AWS::QuickSight::DLPSetting";
        public const string Dashboard = "AWS::QuickSight::Dashboard";
        public const string DataSet = "AWS::QuickSight::DataSet";
        public const string DataSource = "AWS::QuickSight::DataSource";
        public const string Flow = "AWS::QuickSight::Flow";
        public const string Folder = "AWS::QuickSight::Folder";
        public const string Group = "AWS::QuickSight::Group";
        public const string Ingestion = "AWS::QuickSight::Ingestion";
        public const string KnowledgeBase = "AWS::QuickSight::KnowledgeBase";
        public const string LimitsProfile = "AWS::QuickSight::LimitsProfile";
        public const string OAuthClientApplication = "AWS::QuickSight::OAuthClientApplication";
        public const string RefreshSchedule = "AWS::QuickSight::RefreshSchedule";
        public const string Space = "AWS::QuickSight::Space";
        public const string Template = "AWS::QuickSight::Template";
        public const string Theme = "AWS::QuickSight::Theme";
        public const string Topic = "AWS::QuickSight::Topic";
        public const string TopicV2 = "AWS::QuickSight::TopicV2";
        public const string VPCConnection = "AWS::QuickSight::VPCConnection";
    }
    public class RAM
    {
        public const string Permission = "AWS::RAM::Permission";
        public const string PermissionAssociation = "AWS::RAM::PermissionAssociation";
        public const string PrincipalAssociation = "AWS::RAM::PrincipalAssociation";
        public const string ResourceAssociation = "AWS::RAM::ResourceAssociation";
        public const string ResourceShare = "AWS::RAM::ResourceShare";
        public const string SourceAssociation = "AWS::RAM::SourceAssociation";
    }
    public class RDS
    {
        public const string ClusterSnapshot = "AWS::RDS::ClusterSnapshot";
        public const string CustomDBEngineVersion = "AWS::RDS::CustomDBEngineVersion";
        public const string DBCluster = "AWS::RDS::DBCluster";
        public const string DBClusterAutomatedBackup = "AWS::RDS::DBClusterAutomatedBackup";
        public const string DBClusterEndpoint = "AWS::RDS::DBClusterEndpoint";
        public const string DBClusterParameterGroup = "AWS::RDS::DBClusterParameterGroup";
        public const string DBInstance = "AWS::RDS::DBInstance";
        public const string DBInstanceAutomatedBackup = "AWS::RDS::DBInstanceAutomatedBackup";
        public const string DBParameterGroup = "AWS::RDS::DBParameterGroup";
        public const string DBProxy = "AWS::RDS::DBProxy";
        public const string DBProxyEndpoint = "AWS::RDS::DBProxyEndpoint";
        public const string DBProxyTargetGroup = "AWS::RDS::DBProxyTargetGroup";
        public const string DBSecurityGroup = "AWS::RDS::DBSecurityGroup";
        public const string DBSecurityGroupIngress = "AWS::RDS::DBSecurityGroupIngress";
        public const string DBShardGroup = "AWS::RDS::DBShardGroup";
        public const string DBSnapshot = "AWS::RDS::DBSnapshot";
        public const string DBSubnetGroup = "AWS::RDS::DBSubnetGroup";
        public const string Deployment = "AWS::RDS::Deployment";
        public const string EventSubscription = "AWS::RDS::EventSubscription";
        public const string GlobalCluster = "AWS::RDS::GlobalCluster";
        public const string Integration = "AWS::RDS::Integration";
        public const string OptionGroup = "AWS::RDS::OptionGroup";
        public const string ReservedDBInstance = "AWS::RDS::ReservedDBInstance";
    }
    public class RTBFabric
    {
        public const string InboundExternalLink = "AWS::RTBFabric::InboundExternalLink";
        public const string Link = "AWS::RTBFabric::Link";
        public const string LinkRoutingRule = "AWS::RTBFabric::LinkRoutingRule";
        public const string OutboundExternalLink = "AWS::RTBFabric::OutboundExternalLink";
        public const string RequesterGateway = "AWS::RTBFabric::RequesterGateway";
        public const string ResponderGateway = "AWS::RTBFabric::ResponderGateway";
    }
    public class RUM
    {
        public const string AppMonitor = "AWS::RUM::AppMonitor";
    }
    public class Rbin
    {
        public const string Rule = "AWS::Rbin::Rule";
    }
    public class Redshift
    {
        public const string Cluster = "AWS::Redshift::Cluster";
        public const string ClusterParameterGroup = "AWS::Redshift::ClusterParameterGroup";
        public const string ClusterSecurityGroup = "AWS::Redshift::ClusterSecurityGroup";
        public const string ClusterSecurityGroupIngress = "AWS::Redshift::ClusterSecurityGroupIngress";
        public const string ClusterSubnetGroup = "AWS::Redshift::ClusterSubnetGroup";
        public const string DataShare = "AWS::Redshift::DataShare";
        public const string EndpointAccess = "AWS::Redshift::EndpointAccess";
        public const string EndpointAuthorization = "AWS::Redshift::EndpointAuthorization";
        public const string EventSubscription = "AWS::Redshift::EventSubscription";
        public const string Integration = "AWS::Redshift::Integration";
        public const string QEV2IdcApplication = "AWS::Redshift::QEV2IdcApplication";
        public const string RedshiftIdcApplication = "AWS::Redshift::RedshiftIdcApplication";
        public const string ScheduledAction = "AWS::Redshift::ScheduledAction";
        public const string Snapshot = "AWS::Redshift::Snapshot";
        public const string SnapshotCopyGrant = "AWS::Redshift::SnapshotCopyGrant";
        public const string SnapshotSchedule = "AWS::Redshift::SnapshotSchedule";
        public const string UsageLimit = "AWS::Redshift::UsageLimit";
    }
    public class RedshiftServerless
    {
        public const string ExpressConfiguration = "AWS::RedshiftServerless::ExpressConfiguration";
        public const string Namespace = "AWS::RedshiftServerless::Namespace";
        public const string RecoveryPoint = "AWS::RedshiftServerless::RecoveryPoint";
        public const string Snapshot = "AWS::RedshiftServerless::Snapshot";
        public const string Workgroup = "AWS::RedshiftServerless::Workgroup";
    }
    public class RefactorSpaces
    {
        public const string Application = "AWS::RefactorSpaces::Application";
        public const string Environment = "AWS::RefactorSpaces::Environment";
        public const string Route = "AWS::RefactorSpaces::Route";
        public const string Service = "AWS::RefactorSpaces::Service";
    }
    public class Rekognition
    {
        public const string Collection = "AWS::Rekognition::Collection";
        public const string Dataset = "AWS::Rekognition::Dataset";
        public const string Project = "AWS::Rekognition::Project";
        public const string ProjectVersion = "AWS::Rekognition::ProjectVersion";
        public const string StreamProcessor = "AWS::Rekognition::StreamProcessor";
    }
    public class ResilienceHub
    {
        public const string App = "AWS::ResilienceHub::App";
        public const string AppAssessment = "AWS::ResilienceHub::AppAssessment";
        public const string RecommendationTemplate = "AWS::ResilienceHub::RecommendationTemplate";
        public const string ResiliencyPolicy = "AWS::ResilienceHub::ResiliencyPolicy";
    }
    public class ResilienceHubV2
    {
        public const string Policy = "AWS::ResilienceHubV2::Policy";
        public const string ScoringConfiguration = "AWS::ResilienceHubV2::ScoringConfiguration";
        public const string Service = "AWS::ResilienceHubV2::Service";
        public const string ServiceFunction = "AWS::ResilienceHubV2::ServiceFunction";
        public const string System = "AWS::ResilienceHubV2::System";
        public const string TestTemplate = "AWS::ResilienceHubV2::TestTemplate";
        public const string UserJourney = "AWS::ResilienceHubV2::UserJourney";
    }
    public class ResourceExplorer2
    {
        public const string DefaultViewAssociation = "AWS::ResourceExplorer2::DefaultViewAssociation";
        public const string Index = "AWS::ResourceExplorer2::Index";
        public const string View = "AWS::ResourceExplorer2::View";
    }
    public class ResourceGroups
    {
        public const string Group = "AWS::ResourceGroups::Group";
        public const string TagSyncTask = "AWS::ResourceGroups::TagSyncTask";
    }
    public class RoboMaker
    {
        public const string Fleet = "AWS::RoboMaker::Fleet";
        public const string Robot = "AWS::RoboMaker::Robot";
        public const string RobotApplication = "AWS::RoboMaker::RobotApplication";
        public const string RobotApplicationVersion = "AWS::RoboMaker::RobotApplicationVersion";
        public const string SimulationApplication = "AWS::RoboMaker::SimulationApplication";
        public const string SimulationApplicationVersion = "AWS::RoboMaker::SimulationApplicationVersion";
    }
    public class RolesAnywhere
    {
        public const string CRL = "AWS::RolesAnywhere::CRL";
        public const string Profile = "AWS::RolesAnywhere::Profile";
        public const string Subject = "AWS::RolesAnywhere::Subject";
        public const string TrustAnchor = "AWS::RolesAnywhere::TrustAnchor";
    }
    public class Route53
    {
        public const string CidrCollection = "AWS::Route53::CidrCollection";
        public const string DNSSEC = "AWS::Route53::DNSSEC";
        public const string DelegationSet = "AWS::Route53::DelegationSet";
        public const string HealthCheck = "AWS::Route53::HealthCheck";
        public const string HealthCheckSource = "AWS::Route53::HealthCheckSource";
        public const string HostedZone = "AWS::Route53::HostedZone";
        public const string KeySigningKey = "AWS::Route53::KeySigningKey";
        public const string QueryLoggingConfig = "AWS::Route53::QueryLoggingConfig";
        public const string RecordSet = "AWS::Route53::RecordSet";
        public const string RecordSetGroup = "AWS::Route53::RecordSetGroup";
        public const string RecordSetProtection = "AWS::Route53::RecordSetProtection";
        public const string TrafficPolicy = "AWS::Route53::TrafficPolicy";
        public const string TrafficPolicyInstance = "AWS::Route53::TrafficPolicyInstance";
    }
    public class Route53GlobalResolver
    {
        public const string AccessSource = "AWS::Route53GlobalResolver::AccessSource";
        public const string AccessToken = "AWS::Route53GlobalResolver::AccessToken";
        public const string CoreNetworkEndpoint = "AWS::Route53GlobalResolver::CoreNetworkEndpoint";
        public const string DnsView = "AWS::Route53GlobalResolver::DnsView";
        public const string FirewallDomainList = "AWS::Route53GlobalResolver::FirewallDomainList";
        public const string FirewallRule = "AWS::Route53GlobalResolver::FirewallRule";
        public const string GlobalResolver = "AWS::Route53GlobalResolver::GlobalResolver";
        public const string HostedZoneAssociation = "AWS::Route53GlobalResolver::HostedZoneAssociation";
    }
    public class Route53Profiles
    {
        public const string Profile = "AWS::Route53Profiles::Profile";
        public const string ProfileAssociation = "AWS::Route53Profiles::ProfileAssociation";
        public const string ProfileResourceAssociation = "AWS::Route53Profiles::ProfileResourceAssociation";
    }
    public class Route53RecoveryControl
    {
        public const string Cluster = "AWS::Route53RecoveryControl::Cluster";
        public const string ControlPanel = "AWS::Route53RecoveryControl::ControlPanel";
        public const string RoutingControl = "AWS::Route53RecoveryControl::RoutingControl";
        public const string SafetyRule = "AWS::Route53RecoveryControl::SafetyRule";
    }
    public class Route53RecoveryReadiness
    {
        public const string Cell = "AWS::Route53RecoveryReadiness::Cell";
        public const string ReadinessCheck = "AWS::Route53RecoveryReadiness::ReadinessCheck";
        public const string RecoveryGroup = "AWS::Route53RecoveryReadiness::RecoveryGroup";
        public const string ResourceSet = "AWS::Route53RecoveryReadiness::ResourceSet";
    }
    public class Route53Resolver
    {
        public const string FirewallConfig = "AWS::Route53Resolver::FirewallConfig";
        public const string FirewallDomainList = "AWS::Route53Resolver::FirewallDomainList";
        public const string FirewallRuleGroup = "AWS::Route53Resolver::FirewallRuleGroup";
        public const string FirewallRuleGroupAssociation = "AWS::Route53Resolver::FirewallRuleGroupAssociation";
        public const string OutpostResolver = "AWS::Route53Resolver::OutpostResolver";
        public const string ResolverConfig = "AWS::Route53Resolver::ResolverConfig";
        public const string ResolverDNSSECConfig = "AWS::Route53Resolver::ResolverDNSSECConfig";
        public const string ResolverEndpoint = "AWS::Route53Resolver::ResolverEndpoint";
        public const string ResolverQueryLoggingConfig = "AWS::Route53Resolver::ResolverQueryLoggingConfig";
        public const string ResolverQueryLoggingConfigAssociation = "AWS::Route53Resolver::ResolverQueryLoggingConfigAssociation";
        public const string ResolverRule = "AWS::Route53Resolver::ResolverRule";
        public const string ResolverRuleAssociation = "AWS::Route53Resolver::ResolverRuleAssociation";
    }
    public class S3
    {
        public const string AccessGrant = "AWS::S3::AccessGrant";
        public const string AccessGrantsInstance = "AWS::S3::AccessGrantsInstance";
        public const string AccessGrantsLocation = "AWS::S3::AccessGrantsLocation";
        public const string AccessPoint = "AWS::S3::AccessPoint";
        public const string Bucket = "AWS::S3::Bucket";
        public const string BucketPolicy = "AWS::S3::BucketPolicy";
        public const string Job = "AWS::S3::Job";
        public const string MultiRegionAccessPoint = "AWS::S3::MultiRegionAccessPoint";
        public const string MultiRegionAccessPointPolicy = "AWS::S3::MultiRegionAccessPointPolicy";
        public const string StorageLens = "AWS::S3::StorageLens";
        public const string StorageLensGroup = "AWS::S3::StorageLensGroup";
    }
    public class S3Express
    {
        public const string AccessPoint = "AWS::S3Express::AccessPoint";
        public const string BucketPolicy = "AWS::S3Express::BucketPolicy";
        public const string DirectoryBucket = "AWS::S3Express::DirectoryBucket";
    }
    public class S3Files
    {
        public const string AccessPoint = "AWS::S3Files::AccessPoint";
        public const string FileSystem = "AWS::S3Files::FileSystem";
        public const string FileSystemPolicy = "AWS::S3Files::FileSystemPolicy";
        public const string MountTarget = "AWS::S3Files::MountTarget";
    }
    public class S3ObjectLambda
    {
        public const string AccessPoint = "AWS::S3ObjectLambda::AccessPoint";
        public const string AccessPointPolicy = "AWS::S3ObjectLambda::AccessPointPolicy";
    }
    public class S3Outposts
    {
        public const string AccessPoint = "AWS::S3Outposts::AccessPoint";
        public const string Bucket = "AWS::S3Outposts::Bucket";
        public const string BucketPolicy = "AWS::S3Outposts::BucketPolicy";
        public const string Endpoint = "AWS::S3Outposts::Endpoint";
    }
    public class S3Tables
    {
        public const string Namespace = "AWS::S3Tables::Namespace";
        public const string StorageLens = "AWS::S3Tables::StorageLens";
        public const string Table = "AWS::S3Tables::Table";
        public const string TableBucket = "AWS::S3Tables::TableBucket";
        public const string TableBucketPolicy = "AWS::S3Tables::TableBucketPolicy";
        public const string TablePolicy = "AWS::S3Tables::TablePolicy";
    }
    public class S3Vectors
    {
        public const string Index = "AWS::S3Vectors::Index";
        public const string VectorBucket = "AWS::S3Vectors::VectorBucket";
        public const string VectorBucketPolicy = "AWS::S3Vectors::VectorBucketPolicy";
    }
    public class SCN
    {
        public const string DataIntegrationFlow = "AWS::SCN::DataIntegrationFlow";
        public const string Dataset = "AWS::SCN::Dataset";
        public const string Instance = "AWS::SCN::Instance";
        public const string Namespace = "AWS::SCN::Namespace";
    }
    public class SDB
    {
        public const string Domain = "AWS::SDB::Domain";
    }
    public class SES
    {
        public const string ConfigurationSet = "AWS::SES::ConfigurationSet";
        public const string ConfigurationSetEventDestination = "AWS::SES::ConfigurationSetEventDestination";
        public const string ContactList = "AWS::SES::ContactList";
        public const string CustomVerificationEmailTemplate = "AWS::SES::CustomVerificationEmailTemplate";
        public const string DedicatedIpPool = "AWS::SES::DedicatedIpPool";
        public const string EmailIdentity = "AWS::SES::EmailIdentity";
        public const string EmailIdentityCertificate = "AWS::SES::EmailIdentityCertificate";
        public const string MailManagerAddonInstance = "AWS::SES::MailManagerAddonInstance";
        public const string MailManagerAddonSubscription = "AWS::SES::MailManagerAddonSubscription";
        public const string MailManagerAddressList = "AWS::SES::MailManagerAddressList";
        public const string MailManagerArchive = "AWS::SES::MailManagerArchive";
        public const string MailManagerIngressPoint = "AWS::SES::MailManagerIngressPoint";
        public const string MailManagerRelay = "AWS::SES::MailManagerRelay";
        public const string MailManagerRuleSet = "AWS::SES::MailManagerRuleSet";
        public const string MailManagerTrafficPolicy = "AWS::SES::MailManagerTrafficPolicy";
        public const string MultiRegionEndpoint = "AWS::SES::MultiRegionEndpoint";
        public const string ReceiptFilter = "AWS::SES::ReceiptFilter";
        public const string ReceiptRule = "AWS::SES::ReceiptRule";
        public const string ReceiptRuleSet = "AWS::SES::ReceiptRuleSet";
        public const string Template = "AWS::SES::Template";
        public const string Tenant = "AWS::SES::Tenant";
        public const string VdmAttributes = "AWS::SES::VdmAttributes";
    }
    public class SMSVOICE
    {
        public const string ConfigurationSet = "AWS::SMSVOICE::ConfigurationSet";
        public const string NotifyConfiguration = "AWS::SMSVOICE::NotifyConfiguration";
        public const string OptOutList = "AWS::SMSVOICE::OptOutList";
        public const string PhoneNumber = "AWS::SMSVOICE::PhoneNumber";
        public const string Pool = "AWS::SMSVOICE::Pool";
        public const string ProtectConfiguration = "AWS::SMSVOICE::ProtectConfiguration";
        public const string RcsAgent = "AWS::SMSVOICE::RcsAgent";
        public const string Registration = "AWS::SMSVOICE::Registration";
        public const string RegistrationAttachment = "AWS::SMSVOICE::RegistrationAttachment";
        public const string ResourcePolicy = "AWS::SMSVOICE::ResourcePolicy";
        public const string SenderId = "AWS::SMSVOICE::SenderId";
        public const string VerifiedDestinationNumber = "AWS::SMSVOICE::VerifiedDestinationNumber";
    }
    public class SNS
    {
        public const string Subscription = "AWS::SNS::Subscription";
        public const string Topic = "AWS::SNS::Topic";
        public const string TopicInlinePolicy = "AWS::SNS::TopicInlinePolicy";
        public const string TopicPolicy = "AWS::SNS::TopicPolicy";
    }
    public class SQS
    {
        public const string Queue = "AWS::SQS::Queue";
        public const string QueueInlinePolicy = "AWS::SQS::QueueInlinePolicy";
        public const string QueuePolicy = "AWS::SQS::QueuePolicy";
    }
    public class SSM
    {
        public const string Association = "AWS::SSM::Association";
        public const string AutomationExecution = "AWS::SSM::AutomationExecution";
        public const string CloudConnector = "AWS::SSM::CloudConnector";
        public const string DefaultHostManagementConfiguration = "AWS::SSM::DefaultHostManagementConfiguration";
        public const string Document = "AWS::SSM::Document";
        public const string MaintenanceWindow = "AWS::SSM::MaintenanceWindow";
        public const string MaintenanceWindowTarget = "AWS::SSM::MaintenanceWindowTarget";
        public const string MaintenanceWindowTask = "AWS::SSM::MaintenanceWindowTask";
        public const string ManagedInstance = "AWS::SSM::ManagedInstance";
        public const string OpsItem = "AWS::SSM::OpsItem";
        public const string Parameter = "AWS::SSM::Parameter";
        public const string PatchBaseline = "AWS::SSM::PatchBaseline";
        public const string ResourceDataSync = "AWS::SSM::ResourceDataSync";
        public const string ResourcePolicy = "AWS::SSM::ResourcePolicy";
        public const string ServiceSetting = "AWS::SSM::ServiceSetting";
        public const string Session = "AWS::SSM::Session";
    }
    public class SSMContacts
    {
        public const string Contact = "AWS::SSMContacts::Contact";
        public const string ContactChannel = "AWS::SSMContacts::ContactChannel";
        public const string Plan = "AWS::SSMContacts::Plan";
        public const string Rotation = "AWS::SSMContacts::Rotation";
    }
    public class SSMGuiConnect
    {
        public const string Preferences = "AWS::SSMGuiConnect::Preferences";
    }
    public class SSMIncidents
    {
        public const string ReplicationSet = "AWS::SSMIncidents::ReplicationSet";
        public const string ResponsePlan = "AWS::SSMIncidents::ResponsePlan";
    }
    public class SSMQuickSetup
    {
        public const string ConfigurationManager = "AWS::SSMQuickSetup::ConfigurationManager";
        public const string LifecycleAutomation = "AWS::SSMQuickSetup::LifecycleAutomation";
    }
    public class SSO
    {
        public const string Application = "AWS::SSO::Application";
        public const string ApplicationAssignment = "AWS::SSO::ApplicationAssignment";
        public const string ApplicationProvider = "AWS::SSO::ApplicationProvider";
        public const string Assignment = "AWS::SSO::Assignment";
        public const string Instance = "AWS::SSO::Instance";
        public const string InstanceAccessControlAttributeConfiguration = "AWS::SSO::InstanceAccessControlAttributeConfiguration";
        public const string PermissionSet = "AWS::SSO::PermissionSet";
    }
    public class SWF
    {
        public const string Domain = "AWS::SWF::Domain";
    }
    public class SageMaker
    {
        public const string AIBenchmarkJob = "AWS::SageMaker::AIBenchmarkJob";
        public const string AIRecommendationJob = "AWS::SageMaker::AIRecommendationJob";
        public const string AIWorkloadConfig = "AWS::SageMaker::AIWorkloadConfig";
        public const string Action = "AWS::SageMaker::Action";
        public const string Algorithm = "AWS::SageMaker::Algorithm";
        public const string App = "AWS::SageMaker::App";
        public const string AppImageConfig = "AWS::SageMaker::AppImageConfig";
        public const string Artifact = "AWS::SageMaker::Artifact";
        public const string AutoMLJob = "AWS::SageMaker::AutoMLJob";
        public const string Cluster = "AWS::SageMaker::Cluster";
        public const string ClusterSchedulerConfig = "AWS::SageMaker::ClusterSchedulerConfig";
        public const string CodeRepository = "AWS::SageMaker::CodeRepository";
        public const string ComputeQuota = "AWS::SageMaker::ComputeQuota";
        public const string Context = "AWS::SageMaker::Context";
        public const string DataQualityJobDefinition = "AWS::SageMaker::DataQualityJobDefinition";
        public const string Device = "AWS::SageMaker::Device";
        public const string DeviceFleet = "AWS::SageMaker::DeviceFleet";
        public const string Domain = "AWS::SageMaker::Domain";
        public const string Endpoint = "AWS::SageMaker::Endpoint";
        public const string EndpointConfig = "AWS::SageMaker::EndpointConfig";
        public const string EndpointPolicy = "AWS::SageMaker::EndpointPolicy";
        public const string Experiment = "AWS::SageMaker::Experiment";
        public const string Extension = "AWS::SageMaker::Extension";
        public const string FeatureGroup = "AWS::SageMaker::FeatureGroup";
        public const string Hub = "AWS::SageMaker::Hub";
        public const string HubContentVersion = "AWS::SageMaker::HubContentVersion";
        public const string HumanTaskUi = "AWS::SageMaker::HumanTaskUi";
        public const string HyperParameterTuningJob = "AWS::SageMaker::HyperParameterTuningJob";
        public const string Image = "AWS::SageMaker::Image";
        public const string ImageVersion = "AWS::SageMaker::ImageVersion";
        public const string InferenceComponent = "AWS::SageMaker::InferenceComponent";
        public const string InferenceExperiment = "AWS::SageMaker::InferenceExperiment";
        public const string InferenceRouter = "AWS::SageMaker::InferenceRouter";
        public const string MlflowApp = "AWS::SageMaker::MlflowApp";
        public const string MlflowTrackingServer = "AWS::SageMaker::MlflowTrackingServer";
        public const string Model = "AWS::SageMaker::Model";
        public const string ModelBiasJobDefinition = "AWS::SageMaker::ModelBiasJobDefinition";
        public const string ModelCard = "AWS::SageMaker::ModelCard";
        public const string ModelCardExportJob = "AWS::SageMaker::ModelCardExportJob";
        public const string ModelExplainabilityJobDefinition = "AWS::SageMaker::ModelExplainabilityJobDefinition";
        public const string ModelPackage = "AWS::SageMaker::ModelPackage";
        public const string ModelPackageGroup = "AWS::SageMaker::ModelPackageGroup";
        public const string ModelQualityJobDefinition = "AWS::SageMaker::ModelQualityJobDefinition";
        public const string MonitoringSchedule = "AWS::SageMaker::MonitoringSchedule";
        public const string NotebookInstance = "AWS::SageMaker::NotebookInstance";
        public const string NotebookInstanceLifecycleConfig = "AWS::SageMaker::NotebookInstanceLifecycleConfig";
        public const string OptimizationJob = "AWS::SageMaker::OptimizationJob";
        public const string PartnerApp = "AWS::SageMaker::PartnerApp";
        public const string Pipeline = "AWS::SageMaker::Pipeline";
        public const string PipelineExecution = "AWS::SageMaker::PipelineExecution";
        public const string ProcessingJob = "AWS::SageMaker::ProcessingJob";
        public const string Project = "AWS::SageMaker::Project";
        public const string ReservedCapacity = "AWS::SageMaker::ReservedCapacity";
        public const string Space = "AWS::SageMaker::Space";
        public const string StudioLifecycleConfig = "AWS::SageMaker::StudioLifecycleConfig";
        public const string TrainingJob = "AWS::SageMaker::TrainingJob";
        public const string TrainingPlan = "AWS::SageMaker::TrainingPlan";
        public const string TransformJob = "AWS::SageMaker::TransformJob";
        public const string TrialComponent = "AWS::SageMaker::TrialComponent";
        public const string UserProfile = "AWS::SageMaker::UserProfile";
        public const string Workforce = "AWS::SageMaker::Workforce";
        public const string Workteam = "AWS::SageMaker::Workteam";
    }
    public class SavingsPlans
    {
        public const string SavingsPlan = "AWS::SavingsPlans::SavingsPlan";
    }
    public class Scheduler
    {
        public const string Schedule = "AWS::Scheduler::Schedule";
        public const string ScheduleGroup = "AWS::Scheduler::ScheduleGroup";
    }
    public class SecretsManager
    {
        public const string ResourcePolicy = "AWS::SecretsManager::ResourcePolicy";
        public const string RotationSchedule = "AWS::SecretsManager::RotationSchedule";
        public const string Secret = "AWS::SecretsManager::Secret";
        public const string SecretTargetAttachment = "AWS::SecretsManager::SecretTargetAttachment";
    }
    public class SecurityAgent
    {
        public const string AgentSpace = "AWS::SecurityAgent::AgentSpace";
        public const string Application = "AWS::SecurityAgent::Application";
        public const string Artifact = "AWS::SecurityAgent::Artifact";
        public const string Integration = "AWS::SecurityAgent::Integration";
        public const string Pentest = "AWS::SecurityAgent::Pentest";
        public const string PentestJob = "AWS::SecurityAgent::PentestJob";
        public const string PentestTask = "AWS::SecurityAgent::PentestTask";
        public const string PrivateConnection = "AWS::SecurityAgent::PrivateConnection";
        public const string SecurityRequirementPack = "AWS::SecurityAgent::SecurityRequirementPack";
        public const string TargetDomain = "AWS::SecurityAgent::TargetDomain";
    }
    public class SecurityHub
    {
        public const string ActionTarget = "AWS::SecurityHub::ActionTarget";
        public const string AggregatorV2 = "AWS::SecurityHub::AggregatorV2";
        public const string AutomationRule = "AWS::SecurityHub::AutomationRule";
        public const string AutomationRuleV2 = "AWS::SecurityHub::AutomationRuleV2";
        public const string ConfigurationPolicy = "AWS::SecurityHub::ConfigurationPolicy";
        public const string Connector = "AWS::SecurityHub::Connector";
        public const string ConnectorV2 = "AWS::SecurityHub::ConnectorV2";
        public const string DelegatedAdmin = "AWS::SecurityHub::DelegatedAdmin";
        public const string FindingAggregator = "AWS::SecurityHub::FindingAggregator";
        public const string Hub = "AWS::SecurityHub::Hub";
        public const string HubV2 = "AWS::SecurityHub::HubV2";
        public const string Insight = "AWS::SecurityHub::Insight";
        public const string OrganizationConfiguration = "AWS::SecurityHub::OrganizationConfiguration";
        public const string PolicyAssociation = "AWS::SecurityHub::PolicyAssociation";
        public const string ProductSubscription = "AWS::SecurityHub::ProductSubscription";
        public const string SecurityControl = "AWS::SecurityHub::SecurityControl";
        public const string Standard = "AWS::SecurityHub::Standard";
    }
    public class SecurityLake
    {
        public const string AwsLogSource = "AWS::SecurityLake::AwsLogSource";
        public const string DataLake = "AWS::SecurityLake::DataLake";
        public const string Subscriber = "AWS::SecurityLake::Subscriber";
        public const string SubscriberNotification = "AWS::SecurityLake::SubscriberNotification";
    }
    public class ServerlessRepo
    {
        public const string Application = "AWS::ServerlessRepo::Application";
    }
    public class ServiceCatalog
    {
        public const string AcceptedPortfolioShare = "AWS::ServiceCatalog::AcceptedPortfolioShare";
        public const string CloudFormationProduct = "AWS::ServiceCatalog::CloudFormationProduct";
        public const string CloudFormationProvisionedProduct = "AWS::ServiceCatalog::CloudFormationProvisionedProduct";
        public const string LaunchNotificationConstraint = "AWS::ServiceCatalog::LaunchNotificationConstraint";
        public const string LaunchRoleConstraint = "AWS::ServiceCatalog::LaunchRoleConstraint";
        public const string LaunchTemplateConstraint = "AWS::ServiceCatalog::LaunchTemplateConstraint";
        public const string Portfolio = "AWS::ServiceCatalog::Portfolio";
        public const string PortfolioPrincipalAssociation = "AWS::ServiceCatalog::PortfolioPrincipalAssociation";
        public const string PortfolioProductAssociation = "AWS::ServiceCatalog::PortfolioProductAssociation";
        public const string PortfolioShare = "AWS::ServiceCatalog::PortfolioShare";
        public const string ResourceUpdateConstraint = "AWS::ServiceCatalog::ResourceUpdateConstraint";
        public const string ServiceAction = "AWS::ServiceCatalog::ServiceAction";
        public const string ServiceActionAssociation = "AWS::ServiceCatalog::ServiceActionAssociation";
        public const string StackSetConstraint = "AWS::ServiceCatalog::StackSetConstraint";
        public const string TagOption = "AWS::ServiceCatalog::TagOption";
        public const string TagOptionAssociation = "AWS::ServiceCatalog::TagOptionAssociation";
    }
    public class ServiceCatalogAppRegistry
    {
        public const string Application = "AWS::ServiceCatalogAppRegistry::Application";
        public const string AttributeGroup = "AWS::ServiceCatalogAppRegistry::AttributeGroup";
        public const string AttributeGroupAssociation = "AWS::ServiceCatalogAppRegistry::AttributeGroupAssociation";
        public const string ResourceAssociation = "AWS::ServiceCatalogAppRegistry::ResourceAssociation";
    }
    public class ServiceDiscovery
    {
        public const string HttpNamespace = "AWS::ServiceDiscovery::HttpNamespace";
        public const string Instance = "AWS::ServiceDiscovery::Instance";
        public const string PrivateDnsNamespace = "AWS::ServiceDiscovery::PrivateDnsNamespace";
        public const string PublicDnsNamespace = "AWS::ServiceDiscovery::PublicDnsNamespace";
        public const string Service = "AWS::ServiceDiscovery::Service";
    }
    public class ServiceQuotas
    {
        public const string Quota = "AWS::ServiceQuotas::Quota";
    }
    public class Shield
    {
        public const string DRTAccess = "AWS::Shield::DRTAccess";
        public const string ProactiveEngagement = "AWS::Shield::ProactiveEngagement";
        public const string Protection = "AWS::Shield::Protection";
        public const string ProtectionGroup = "AWS::Shield::ProtectionGroup";
    }
    public class Signer
    {
        public const string ProfilePermission = "AWS::Signer::ProfilePermission";
        public const string SigningJob = "AWS::Signer::SigningJob";
        public const string SigningProfile = "AWS::Signer::SigningProfile";
    }
    public class SimSpaceWeaver
    {
        public const string Simulation = "AWS::SimSpaceWeaver::Simulation";
    }
    public class States
    {
        public const string Execution = "AWS::States::Execution";
    }
    public class StepFunctions
    {
        public const string Activity = "AWS::StepFunctions::Activity";
        public const string MapRun = "AWS::StepFunctions::MapRun";
        public const string StateMachine = "AWS::StepFunctions::StateMachine";
        public const string StateMachineAlias = "AWS::StepFunctions::StateMachineAlias";
        public const string StateMachineVersion = "AWS::StepFunctions::StateMachineVersion";
    }
    public class StorageGateway
    {
        public const string CacheReport = "AWS::StorageGateway::CacheReport";
        public const string Device = "AWS::StorageGateway::Device";
        public const string Gateway = "AWS::StorageGateway::Gateway";
        public const string NFSFileShare = "AWS::StorageGateway::NFSFileShare";
        public const string SMBFileShare = "AWS::StorageGateway::SMBFileShare";
        public const string Tape = "AWS::StorageGateway::Tape";
        public const string TapePool = "AWS::StorageGateway::TapePool";
        public const string Volume = "AWS::StorageGateway::Volume";
    }
    public class SupportApp
    {
        public const string AccountAlias = "AWS::SupportApp::AccountAlias";
        public const string SlackChannelConfiguration = "AWS::SupportApp::SlackChannelConfiguration";
        public const string SlackWorkspaceConfiguration = "AWS::SupportApp::SlackWorkspaceConfiguration";
    }
    public class SupportAuthZ
    {
        public const string SupportPermit = "AWS::SupportAuthZ::SupportPermit";
    }
    public class Synthetics
    {
        public const string Canary = "AWS::Synthetics::Canary";
        public const string Group = "AWS::Synthetics::Group";
    }
    public class SystemsManagerSAP
    {
        public const string Application = "AWS::SystemsManagerSAP::Application";
    }
    public class Textract
    {
        public const string Adapter = "AWS::Textract::Adapter";
    }
    public class ThinClient
    {
        public const string SoftwareSet = "AWS::ThinClient::SoftwareSet";
    }
    public class Timestream
    {
        public const string Database = "AWS::Timestream::Database";
        public const string InfluxDBBackup = "AWS::Timestream::InfluxDBBackup";
        public const string InfluxDBCluster = "AWS::Timestream::InfluxDBCluster";
        public const string InfluxDBInstance = "AWS::Timestream::InfluxDBInstance";
        public const string InfluxDBParameterGroup = "AWS::Timestream::InfluxDBParameterGroup";
        public const string ScheduledQuery = "AWS::Timestream::ScheduledQuery";
        public const string Table = "AWS::Timestream::Table";
    }
    public class Transcribe
    {
        public const string CallAnalyticsCategory = "AWS::Transcribe::CallAnalyticsCategory";
        public const string CallAnalyticsJob = "AWS::Transcribe::CallAnalyticsJob";
        public const string LanguageModel = "AWS::Transcribe::LanguageModel";
        public const string MedicalScribeJob = "AWS::Transcribe::MedicalScribeJob";
        public const string MedicalTranscriptionJob = "AWS::Transcribe::MedicalTranscriptionJob";
        public const string MedicalVocabulary = "AWS::Transcribe::MedicalVocabulary";
        public const string TranscriptionJob = "AWS::Transcribe::TranscriptionJob";
        public const string Vocabulary = "AWS::Transcribe::Vocabulary";
        public const string VocabularyFilter = "AWS::Transcribe::VocabularyFilter";
    }
    public class Transfer
    {
        public const string Agreement = "AWS::Transfer::Agreement";
        public const string Certificate = "AWS::Transfer::Certificate";
        public const string Connector = "AWS::Transfer::Connector";
        public const string HostKey = "AWS::Transfer::HostKey";
        public const string Profile = "AWS::Transfer::Profile";
        public const string Server = "AWS::Transfer::Server";
        public const string User = "AWS::Transfer::User";
        public const string WebApp = "AWS::Transfer::WebApp";
        public const string Workflow = "AWS::Transfer::Workflow";
    }
    public class Translate
    {
        public const string ParallelData = "AWS::Translate::ParallelData";
        public const string Terminology = "AWS::Translate::Terminology";
    }
    public class UXC
    {
        public const string AccountCustomization = "AWS::UXC::AccountCustomization";
    }
    public class UserNotifications
    {
        public const string ManagedNotificationConfiguration = "AWS::UserNotifications::ManagedNotificationConfiguration";
        public const string NotificationEvent = "AWS::UserNotifications::NotificationEvent";
    }
    public class VerifiedPermissions
    {
        public const string IdentitySource = "AWS::VerifiedPermissions::IdentitySource";
        public const string Policy = "AWS::VerifiedPermissions::Policy";
        public const string PolicyStore = "AWS::VerifiedPermissions::PolicyStore";
        public const string PolicyStoreAlias = "AWS::VerifiedPermissions::PolicyStoreAlias";
        public const string PolicyTemplate = "AWS::VerifiedPermissions::PolicyTemplate";
    }
    public class VoiceID
    {
        public const string Domain = "AWS::VoiceID::Domain";
    }
    public class VpcLattice
    {
        public const string AccessLogSubscription = "AWS::VpcLattice::AccessLogSubscription";
        public const string AuthPolicy = "AWS::VpcLattice::AuthPolicy";
        public const string DomainVerification = "AWS::VpcLattice::DomainVerification";
        public const string Listener = "AWS::VpcLattice::Listener";
        public const string ResourceConfiguration = "AWS::VpcLattice::ResourceConfiguration";
        public const string ResourceEndpointAssociation = "AWS::VpcLattice::ResourceEndpointAssociation";
        public const string ResourceGateway = "AWS::VpcLattice::ResourceGateway";
        public const string ResourcePolicy = "AWS::VpcLattice::ResourcePolicy";
        public const string Rule = "AWS::VpcLattice::Rule";
        public const string Service = "AWS::VpcLattice::Service";
        public const string ServiceNetwork = "AWS::VpcLattice::ServiceNetwork";
        public const string ServiceNetworkResourceAssociation = "AWS::VpcLattice::ServiceNetworkResourceAssociation";
        public const string ServiceNetworkServiceAssociation = "AWS::VpcLattice::ServiceNetworkServiceAssociation";
        public const string ServiceNetworkVpcAssociation = "AWS::VpcLattice::ServiceNetworkVpcAssociation";
        public const string TargetGroup = "AWS::VpcLattice::TargetGroup";
    }
    public class WAF
    {
        public const string ByteMatchSet = "AWS::WAF::ByteMatchSet";
        public const string IPSet = "AWS::WAF::IPSet";
        public const string Rule = "AWS::WAF::Rule";
        public const string SizeConstraintSet = "AWS::WAF::SizeConstraintSet";
        public const string SqlInjectionMatchSet = "AWS::WAF::SqlInjectionMatchSet";
        public const string WebACL = "AWS::WAF::WebACL";
        public const string XssMatchSet = "AWS::WAF::XssMatchSet";
    }
    public class WAFRegional
    {
        public const string ByteMatchSet = "AWS::WAFRegional::ByteMatchSet";
        public const string GeoMatchSet = "AWS::WAFRegional::GeoMatchSet";
        public const string IPSet = "AWS::WAFRegional::IPSet";
        public const string RateBasedRule = "AWS::WAFRegional::RateBasedRule";
        public const string RegexPatternSet = "AWS::WAFRegional::RegexPatternSet";
        public const string Rule = "AWS::WAFRegional::Rule";
        public const string SizeConstraintSet = "AWS::WAFRegional::SizeConstraintSet";
        public const string SqlInjectionMatchSet = "AWS::WAFRegional::SqlInjectionMatchSet";
        public const string WebACL = "AWS::WAFRegional::WebACL";
        public const string WebACLAssociation = "AWS::WAFRegional::WebACLAssociation";
        public const string XssMatchSet = "AWS::WAFRegional::XssMatchSet";
    }
    public class WAFv2
    {
        public const string IPSet = "AWS::WAFv2::IPSet";
        public const string LoggingConfiguration = "AWS::WAFv2::LoggingConfiguration";
        public const string RegexPatternSet = "AWS::WAFv2::RegexPatternSet";
        public const string RuleGroup = "AWS::WAFv2::RuleGroup";
        public const string WebACL = "AWS::WAFv2::WebACL";
        public const string WebACLAssociation = "AWS::WAFv2::WebACLAssociation";
    }
    public class WellArchitected
    {
        public const string AgentContext = "AWS::WellArchitected::AgentContext";
        public const string AgentGoal = "AWS::WellArchitected::AgentGoal";
        public const string AgentOrganizationalProfile = "AWS::WellArchitected::AgentOrganizationalProfile";
        public const string AgentProfile = "AWS::WellArchitected::AgentProfile";
        public const string AgentProfilePolicy = "AWS::WellArchitected::AgentProfilePolicy";
        public const string Lens = "AWS::WellArchitected::Lens";
        public const string Profile = "AWS::WellArchitected::Profile";
        public const string ReviewTemplate = "AWS::WellArchitected::ReviewTemplate";
        public const string Workload = "AWS::WellArchitected::Workload";
    }
    public class Wickr
    {
        public const string Network = "AWS::Wickr::Network";
    }
    public class Wisdom
    {
        public const string AIAgent = "AWS::Wisdom::AIAgent";
        public const string AIAgentVersion = "AWS::Wisdom::AIAgentVersion";
        public const string AIGuardrail = "AWS::Wisdom::AIGuardrail";
        public const string AIGuardrailVersion = "AWS::Wisdom::AIGuardrailVersion";
        public const string AIPrompt = "AWS::Wisdom::AIPrompt";
        public const string AIPromptVersion = "AWS::Wisdom::AIPromptVersion";
        public const string Assistant = "AWS::Wisdom::Assistant";
        public const string AssistantAssociation = "AWS::Wisdom::AssistantAssociation";
        public const string Content = "AWS::Wisdom::Content";
        public const string ContentAssociation = "AWS::Wisdom::ContentAssociation";
        public const string KnowledgeBase = "AWS::Wisdom::KnowledgeBase";
        public const string MessageTemplate = "AWS::Wisdom::MessageTemplate";
        public const string MessageTemplateVersion = "AWS::Wisdom::MessageTemplateVersion";
        public const string QuickResponse = "AWS::Wisdom::QuickResponse";
        public const string Session = "AWS::Wisdom::Session";
    }
    public class WorkSpaces
    {
        public const string ConnectionAlias = "AWS::WorkSpaces::ConnectionAlias";
        public const string Directory = "AWS::WorkSpaces::Directory";
        public const string WorkSpaceApplication = "AWS::WorkSpaces::WorkSpaceApplication";
        public const string Workspace = "AWS::WorkSpaces::Workspace";
        public const string WorkspaceBundle = "AWS::WorkSpaces::WorkspaceBundle";
        public const string WorkspaceImage = "AWS::WorkSpaces::WorkspaceImage";
        public const string WorkspaceIpGroup = "AWS::WorkSpaces::WorkspaceIpGroup";
        public const string WorkspacesPool = "AWS::WorkSpaces::WorkspacesPool";
    }
    public class WorkSpacesThinClient
    {
        public const string Environment = "AWS::WorkSpacesThinClient::Environment";
    }
    public class WorkSpacesWeb
    {
        public const string BrowserSettings = "AWS::WorkSpacesWeb::BrowserSettings";
        public const string DataProtectionSettings = "AWS::WorkSpacesWeb::DataProtectionSettings";
        public const string IdentityProvider = "AWS::WorkSpacesWeb::IdentityProvider";
        public const string IpAccessSettings = "AWS::WorkSpacesWeb::IpAccessSettings";
        public const string NetworkSettings = "AWS::WorkSpacesWeb::NetworkSettings";
        public const string Portal = "AWS::WorkSpacesWeb::Portal";
        public const string SessionLogger = "AWS::WorkSpacesWeb::SessionLogger";
        public const string TrustStore = "AWS::WorkSpacesWeb::TrustStore";
        public const string UserAccessLoggingSettings = "AWS::WorkSpacesWeb::UserAccessLoggingSettings";
        public const string UserSettings = "AWS::WorkSpacesWeb::UserSettings";
    }
    public class WorkspacesInstances
    {
        public const string Volume = "AWS::WorkspacesInstances::Volume";
        public const string VolumeAssociation = "AWS::WorkspacesInstances::VolumeAssociation";
        public const string WorkspaceInstance = "AWS::WorkspacesInstances::WorkspaceInstance";
    }
    public class XRay
    {
        public const string Group = "AWS::XRay::Group";
        public const string ResourcePolicy = "AWS::XRay::ResourcePolicy";
        public const string SamplingRule = "AWS::XRay::SamplingRule";
        public const string TransactionSearchConfig = "AWS::XRay::TransactionSearchConfig";
    }
}
public class Alexa
{
    public class ASK
    {
        public const string Skill = "Alexa::ASK::Skill";
    }
}
