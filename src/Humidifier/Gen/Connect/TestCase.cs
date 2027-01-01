namespace Humidifier.Connect
{
    using global::System.Collections.Generic;
    using TestCaseTypes;

    public class TestCase : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveName, IHaveTags, IHaveDescription, IHaveStatus, IHaveInstanceArn, IHaveContent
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
        public dynamic Status { get; set; }
        /// <summary>
        /// Description
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connect-testcase.html#cfn-connect-testcase-description
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public dynamic Description { get; set; }

        /// <summary>
        /// Content
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connect-testcase.html#cfn-connect-testcase-content
        /// Required: True
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public dynamic Content { get; set; }

        /// <summary>
        /// InstanceArn
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connect-testcase.html#cfn-connect-testcase-instancearn
        /// Required: True
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public dynamic InstanceArn { get; set; }
        /// <summary>
        /// SyntheticCustomerConfiguration
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connect-testcase.html#cfn-connect-testcase-syntheticcustomerconfiguration
        /// Required: False
        /// UpdateType: Mutable
        /// Type: SyntheticCustomerConfiguration
        /// </summary>
        public Humidifier.Connect.TestCaseTypes.SyntheticCustomerConfiguration SyntheticCustomerConfiguration { get; set; }
        /// <summary>
        /// EntryPoint
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connect-testcase.html#cfn-connect-testcase-entrypoint
        /// Required: False
        /// UpdateType: Mutable
        /// Type: EntryPoint
        /// </summary>
        public Humidifier.Connect.TestCaseTypes.EntryPoint EntryPoint { get; set; }
        /// <summary>
        /// InitializationData
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connect-testcase.html#cfn-connect-testcase-initializationdata
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public dynamic InitializationData { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connect-testcase.html#cfn-connect-testcase-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public List<Humidifier.Tag> Tags { get; set; }
        public dynamic Name { get => GivenName; set => GivenName = value; }
    }

    namespace TestCaseTypes
    {
        public class ChatEntryPointParameters : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// FlowId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-chatentrypointparameters.html#cfn-connect-testcase-chatentrypointparameters-flowid
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic FlowId { get; set; }
        }

        public class EntryPoint : Humidifier.Base.BaseSubResource, IHaveType
        {
            /// <summary>
            /// Type
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-entrypoint.html#cfn-connect-testcase-entrypoint-type
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Type { get; set; }
            /// <summary>
            /// ChatEntryPointParameters
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-entrypoint.html#cfn-connect-testcase-entrypoint-chatentrypointparameters
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ChatEntryPointParameters
            /// </summary>
            public Humidifier.Connect.TestCaseTypes.ChatEntryPointParameters ChatEntryPointParameters { get; set; }
            /// <summary>
            /// VoiceCallEntryPointParameters
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-entrypoint.html#cfn-connect-testcase-entrypoint-voicecallentrypointparameters
            /// Required: False
            /// UpdateType: Mutable
            /// Type: VoiceCallEntryPointParameters
            /// </summary>
            public Humidifier.Connect.TestCaseTypes.VoiceCallEntryPointParameters VoiceCallEntryPointParameters { get; set; }
        }

        public class ScenarioKnownInput : Humidifier.Base.BaseSubResource, IHaveInputName
        {
            /// <summary>
            /// InputValue
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-scenarioknowninput.html#cfn-connect-testcase-scenarioknowninput-inputvalue
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic InputValue { get; set; }
            /// <summary>
            /// InputName
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-scenarioknowninput.html#cfn-connect-testcase-scenarioknowninput-inputname
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic InputName { get; set; }
        }

        public class ScenarioStopConditions : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// MaxTurns
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-scenariostopconditions.html#cfn-connect-testcase-scenariostopconditions-maxturns
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public dynamic MaxTurns { get; set; }
        }

        public class SyntheticCustomerConfiguration : Humidifier.Base.BaseSubResource, IHaveEnabled
        {
            /// <summary>
            /// Persona
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-syntheticcustomerconfiguration.html#cfn-connect-testcase-syntheticcustomerconfiguration-persona
            /// Required: False
            /// UpdateType: Mutable
            /// Type: SyntheticCustomerPersona
            /// </summary>
            public Humidifier.Connect.TestCaseTypes.SyntheticCustomerPersona Persona { get; set; }
            /// <summary>
            /// Enabled
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-syntheticcustomerconfiguration.html#cfn-connect-testcase-syntheticcustomerconfiguration-enabled
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: Boolean
            /// </summary>
            public dynamic Enabled { get; set; }
            /// <summary>
            /// Scenario
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-syntheticcustomerconfiguration.html#cfn-connect-testcase-syntheticcustomerconfiguration-scenario
            /// Required: False
            /// UpdateType: Mutable
            /// Type: SyntheticCustomerScenario
            /// </summary>
            public Humidifier.Connect.TestCaseTypes.SyntheticCustomerScenario Scenario { get; set; }
        }

        public class SyntheticCustomerPersona : Humidifier.Base.BaseSubResource, IHaveName, IHaveLanguage
        {
            /// <summary>
            /// VoiceEngine
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-syntheticcustomerpersona.html#cfn-connect-testcase-syntheticcustomerpersona-voiceengine
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic VoiceEngine { get; set; }
            /// <summary>
            /// DomainKnowledge
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-syntheticcustomerpersona.html#cfn-connect-testcase-syntheticcustomerpersona-domainknowledge
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic DomainKnowledge { get; set; }
            /// <summary>
            /// Cooperativeness
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-syntheticcustomerpersona.html#cfn-connect-testcase-syntheticcustomerpersona-cooperativeness
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Cooperativeness { get; set; }
            /// <summary>
            /// Language
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-syntheticcustomerpersona.html#cfn-connect-testcase-syntheticcustomerpersona-language
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Language { get; set; }
            /// <summary>
            /// CommunicationStyle
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-syntheticcustomerpersona.html#cfn-connect-testcase-syntheticcustomerpersona-communicationstyle
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic CommunicationStyle { get; set; }
            /// <summary>
            /// Voice
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-syntheticcustomerpersona.html#cfn-connect-testcase-syntheticcustomerpersona-voice
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Voice { get; set; }
            /// <summary>
            /// EmotionalState
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-syntheticcustomerpersona.html#cfn-connect-testcase-syntheticcustomerpersona-emotionalstate
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic EmotionalState { get; set; }
            /// <summary>
            /// Name
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-syntheticcustomerpersona.html#cfn-connect-testcase-syntheticcustomerpersona-name
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Name { get; set; }
        }

        public class SyntheticCustomerScenario : Humidifier.Base.BaseSubResource, IHaveName
        {
            /// <summary>
            /// Goal
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-syntheticcustomerscenario.html#cfn-connect-testcase-syntheticcustomerscenario-goal
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Goal { get; set; }
            /// <summary>
            /// KnownInputs
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-syntheticcustomerscenario.html#cfn-connect-testcase-syntheticcustomerscenario-knowninputs
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: ScenarioKnownInput
            /// </summary>
            public List<Humidifier.Connect.TestCaseTypes.ScenarioKnownInput> KnownInputs { get; set; }
            /// <summary>
            /// StopConditions
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-syntheticcustomerscenario.html#cfn-connect-testcase-syntheticcustomerscenario-stopconditions
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ScenarioStopConditions
            /// </summary>
            public Humidifier.Connect.TestCaseTypes.ScenarioStopConditions StopConditions { get; set; }
            /// <summary>
            /// InitialQuery
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-syntheticcustomerscenario.html#cfn-connect-testcase-syntheticcustomerscenario-initialquery
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic InitialQuery { get; set; }
            /// <summary>
            /// Name
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-syntheticcustomerscenario.html#cfn-connect-testcase-syntheticcustomerscenario-name
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Name { get; set; }
            /// <summary>
            /// ExpectedOutcome
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-syntheticcustomerscenario.html#cfn-connect-testcase-syntheticcustomerscenario-expectedoutcome
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic ExpectedOutcome { get; set; }
        }

        public class VoiceCallEntryPointParameters : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// FlowId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-voicecallentrypointparameters.html#cfn-connect-testcase-voicecallentrypointparameters-flowid
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic FlowId { get; set; }
            /// <summary>
            /// SourcePhoneNumber
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-voicecallentrypointparameters.html#cfn-connect-testcase-voicecallentrypointparameters-sourcephonenumber
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic SourcePhoneNumber { get; set; }
            /// <summary>
            /// TranscriptionLanguageCodes
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-voicecallentrypointparameters.html#cfn-connect-testcase-voicecallentrypointparameters-transcriptionlanguagecodes
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public dynamic TranscriptionLanguageCodes { get; set; }
            /// <summary>
            /// DestinationPhoneNumber
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-testcase-voicecallentrypointparameters.html#cfn-connect-testcase-voicecallentrypointparameters-destinationphonenumber
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic DestinationPhoneNumber { get; set; }
        }
    }
}