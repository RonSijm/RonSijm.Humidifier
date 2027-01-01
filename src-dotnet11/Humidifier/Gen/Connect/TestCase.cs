namespace Humidifier.Connect
{
    using global::System.Collections.Generic;
    using TestCaseTypes;

    public class TestCase : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveTags, IHaveStatus, IHaveDescription, IHaveContent, IHaveInstanceArn, IHaveConnectTestCaseTypesSyntheticCustomerConfigurationSyntheticCustomerConfiguration, IHaveConnectTestCaseTypesEntryPointEntryPoint, IHaveInitializationData, IHaveName
    {
        public class Attributes
        {
            public static string LastModifiedTime =  "LastModifiedTime" ;
            public static string TestCaseArn =  "TestCaseArn" ;
            public static string LastModifiedRegion =  "LastModifiedRegion" ;
        }

        public override string AWSTypeName { get => AWS.Connect.TestCase; }
        /// <summary>
        /// Status
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connect-testcase.html#cfn-connect-testcase-status
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? Status { get; set; }
        /// <summary>
        /// Description
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connect-testcase.html#cfn-connect-testcase-description
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? Description { get; set; }

        /// <summary>
        /// Content
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connect-testcase.html#cfn-connect-testcase-content
        /// Required: True
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? Content { get; set; }

        /// <summary>
        /// InstanceArn
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connect-testcase.html#cfn-connect-testcase-instancearn
        /// Required: True
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? InstanceArn { get; set; }
        /// <summary>
        /// SyntheticCustomerConfiguration
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connect-testcase.html#cfn-connect-testcase-syntheticcustomerconfiguration
        /// Required: False
        /// UpdateType: Mutable
        /// Type: SyntheticCustomerConfiguration
        /// </summary>
        public Union<Humidifier.Connect.TestCaseTypes.SyntheticCustomerConfiguration, BaseFunction>? SyntheticCustomerConfiguration { get; set; }
        /// <summary>
        /// EntryPoint
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connect-testcase.html#cfn-connect-testcase-entrypoint
        /// Required: False
        /// UpdateType: Mutable
        /// Type: EntryPoint
        /// </summary>
        public Union<Humidifier.Connect.TestCaseTypes.EntryPoint, BaseFunction>? EntryPoint { get; set; }
        /// <summary>
        /// InitializationData
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connect-testcase.html#cfn-connect-testcase-initializationdata
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? InitializationData { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connect-testcase.html#cfn-connect-testcase-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }
        public Union<string, BaseFunction>? Name { get => GivenName; set => GivenName = value; }
    }

    namespace TestCaseTypes
    {
        public class ChatEntryPointParameters : Humidifier.Base.BaseSubResource, IHaveFlowId
        {
            /// <summary>
            /// FlowId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-chatentrypointparameters.html#cfn-connect-testcase-chatentrypointparameters-flowid
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? FlowId { get; set; }
        }

        public class EntryPoint : Humidifier.Base.BaseSubResource, IHaveType, IHaveConnectTestCaseTypesChatEntryPointParametersChatEntryPointParameters, IHaveConnectTestCaseTypesVoiceCallEntryPointParametersVoiceCallEntryPointParameters
        {
            /// <summary>
            /// Type
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-entrypoint.html#cfn-connect-testcase-entrypoint-type
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Type { get; set; }
            /// <summary>
            /// ChatEntryPointParameters
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-entrypoint.html#cfn-connect-testcase-entrypoint-chatentrypointparameters
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ChatEntryPointParameters
            /// </summary>
            public Union<Humidifier.Connect.TestCaseTypes.ChatEntryPointParameters, BaseFunction>? ChatEntryPointParameters { get; set; }
            /// <summary>
            /// VoiceCallEntryPointParameters
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-entrypoint.html#cfn-connect-testcase-entrypoint-voicecallentrypointparameters
            /// Required: False
            /// UpdateType: Mutable
            /// Type: VoiceCallEntryPointParameters
            /// </summary>
            public Union<Humidifier.Connect.TestCaseTypes.VoiceCallEntryPointParameters, BaseFunction>? VoiceCallEntryPointParameters { get; set; }
        }

        public class ScenarioKnownInput : Humidifier.Base.BaseSubResource, IHaveInputValue, IHaveInputName
        {
            /// <summary>
            /// InputValue
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-scenarioknowninput.html#cfn-connect-testcase-scenarioknowninput-inputvalue
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? InputValue { get; set; }
            /// <summary>
            /// InputName
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-scenarioknowninput.html#cfn-connect-testcase-scenarioknowninput-inputname
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? InputName { get; set; }
        }

        public class ScenarioStopConditions : Humidifier.Base.BaseSubResource, IHaveMaxTurns_Integer
        {
            /// <summary>
            /// MaxTurns
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-scenariostopconditions.html#cfn-connect-testcase-scenariostopconditions-maxturns
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? MaxTurns { get; set; }
        }

        public class SyntheticCustomerConfiguration : Humidifier.Base.BaseSubResource, IHaveConnectTestCaseTypesSyntheticCustomerPersonaPersona, IHaveEnabled_Boolean, IHaveConnectTestCaseTypesSyntheticCustomerScenarioScenario
        {
            /// <summary>
            /// Persona
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-syntheticcustomerconfiguration.html#cfn-connect-testcase-syntheticcustomerconfiguration-persona
            /// Required: False
            /// UpdateType: Mutable
            /// Type: SyntheticCustomerPersona
            /// </summary>
            public Union<Humidifier.Connect.TestCaseTypes.SyntheticCustomerPersona, BaseFunction>? Persona { get; set; }
            /// <summary>
            /// Enabled
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-syntheticcustomerconfiguration.html#cfn-connect-testcase-syntheticcustomerconfiguration-enabled
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: Boolean
            /// </summary>
            public Union<bool, BaseFunction>? Enabled { get; set; }
            /// <summary>
            /// Scenario
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-syntheticcustomerconfiguration.html#cfn-connect-testcase-syntheticcustomerconfiguration-scenario
            /// Required: False
            /// UpdateType: Mutable
            /// Type: SyntheticCustomerScenario
            /// </summary>
            public Union<Humidifier.Connect.TestCaseTypes.SyntheticCustomerScenario, BaseFunction>? Scenario { get; set; }
        }

        public class SyntheticCustomerPersona : Humidifier.Base.BaseSubResource, IHaveVoiceEngine, IHaveDomainKnowledge, IHaveCooperativeness, IHaveLanguage, IHaveCommunicationStyle, IHaveVoice, IHaveEmotionalState, IHaveName
        {
            /// <summary>
            /// VoiceEngine
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-syntheticcustomerpersona.html#cfn-connect-testcase-syntheticcustomerpersona-voiceengine
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? VoiceEngine { get; set; }
            /// <summary>
            /// DomainKnowledge
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-syntheticcustomerpersona.html#cfn-connect-testcase-syntheticcustomerpersona-domainknowledge
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? DomainKnowledge { get; set; }
            /// <summary>
            /// Cooperativeness
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-syntheticcustomerpersona.html#cfn-connect-testcase-syntheticcustomerpersona-cooperativeness
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Cooperativeness { get; set; }
            /// <summary>
            /// Language
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-syntheticcustomerpersona.html#cfn-connect-testcase-syntheticcustomerpersona-language
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Language { get; set; }
            /// <summary>
            /// CommunicationStyle
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-syntheticcustomerpersona.html#cfn-connect-testcase-syntheticcustomerpersona-communicationstyle
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? CommunicationStyle { get; set; }
            /// <summary>
            /// Voice
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-syntheticcustomerpersona.html#cfn-connect-testcase-syntheticcustomerpersona-voice
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Voice { get; set; }
            /// <summary>
            /// EmotionalState
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-syntheticcustomerpersona.html#cfn-connect-testcase-syntheticcustomerpersona-emotionalstate
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? EmotionalState { get; set; }
            /// <summary>
            /// Name
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-syntheticcustomerpersona.html#cfn-connect-testcase-syntheticcustomerpersona-name
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Name { get; set; }
        }

        public class SyntheticCustomerScenario : Humidifier.Base.BaseSubResource, IHaveGoal, IHaveListOfConnectTestCaseTypesScenarioKnownInputKnownInputs, IHaveConnectTestCaseTypesScenarioStopConditionsStopConditions, IHaveInitialQuery, IHaveName, IHaveExpectedOutcome
        {
            /// <summary>
            /// Goal
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-syntheticcustomerscenario.html#cfn-connect-testcase-syntheticcustomerscenario-goal
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Goal { get; set; }
            /// <summary>
            /// KnownInputs
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-syntheticcustomerscenario.html#cfn-connect-testcase-syntheticcustomerscenario-knowninputs
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: ScenarioKnownInput
            /// </summary>
            public Union<IReadOnlyList<Humidifier.Connect.TestCaseTypes.ScenarioKnownInput>, IReadOnlyList<Union<Humidifier.Connect.TestCaseTypes.ScenarioKnownInput, BaseFunction>>, BaseFunction>? KnownInputs { get; set; }
            /// <summary>
            /// StopConditions
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-syntheticcustomerscenario.html#cfn-connect-testcase-syntheticcustomerscenario-stopconditions
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ScenarioStopConditions
            /// </summary>
            public Union<Humidifier.Connect.TestCaseTypes.ScenarioStopConditions, BaseFunction>? StopConditions { get; set; }
            /// <summary>
            /// InitialQuery
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-syntheticcustomerscenario.html#cfn-connect-testcase-syntheticcustomerscenario-initialquery
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? InitialQuery { get; set; }
            /// <summary>
            /// Name
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-syntheticcustomerscenario.html#cfn-connect-testcase-syntheticcustomerscenario-name
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Name { get; set; }
            /// <summary>
            /// ExpectedOutcome
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-syntheticcustomerscenario.html#cfn-connect-testcase-syntheticcustomerscenario-expectedoutcome
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ExpectedOutcome { get; set; }
        }

        public class VoiceCallEntryPointParameters : Humidifier.Base.BaseSubResource, IHaveFlowId, IHaveSourcePhoneNumber, IHaveStringListOfTranscriptionLanguageCodes, IHaveDestinationPhoneNumber
        {
            /// <summary>
            /// FlowId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-voicecallentrypointparameters.html#cfn-connect-testcase-voicecallentrypointparameters-flowid
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? FlowId { get; set; }
            /// <summary>
            /// SourcePhoneNumber
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-voicecallentrypointparameters.html#cfn-connect-testcase-voicecallentrypointparameters-sourcephonenumber
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? SourcePhoneNumber { get; set; }
            /// <summary>
            /// TranscriptionLanguageCodes
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-voicecallentrypointparameters.html#cfn-connect-testcase-voicecallentrypointparameters-transcriptionlanguagecodes
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? TranscriptionLanguageCodes { get; set; }
            /// <summary>
            /// DestinationPhoneNumber
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-voicecallentrypointparameters.html#cfn-connect-testcase-voicecallentrypointparameters-destinationphonenumber
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? DestinationPhoneNumber { get; set; }
        }
    }
}