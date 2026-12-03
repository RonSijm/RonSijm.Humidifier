namespace Humidifier.SageMaker
{
    using global::System.Collections.Generic;
    using InferenceRouterTypes;

    public class InferenceRouter : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveTags
    {
        public class Attributes
        {
            public static string Status =  "Status" ;
            public static string InferenceRouterArn =  "InferenceRouterArn" ;
            public static string CreationTime =  "CreationTime" ;
            public static string LastModifiedTime =  "LastModifiedTime" ;
        }

        public override string AWSTypeName { get => AWS.SageMaker.InferenceRouter; }

        /// <summary>
        /// RoutingTargets
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-sagemaker-inferencerouter.html#cfn-sagemaker-inferencerouter-routingtargets
        /// Required: True
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: RoutingTarget
        /// </summary>
        [Required]
        public List<Humidifier.SageMaker.InferenceRouterTypes.RoutingTarget> RoutingTargets { get; set; }
        public dynamic InferenceRouterName { get => GivenName; set => GivenName = value; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-sagemaker-inferencerouter.html#cfn-sagemaker-inferencerouter-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public List<Humidifier.Tag> Tags { get; set; }
    }

    namespace InferenceRouterTypes
    {
        public class AsyncInferenceClientConfig : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// MaxTimeInBacklogSeconds
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-sagemaker-inferencerouter-asyncinferenceclientconfig.html#cfn-sagemaker-inferencerouter-asyncinferenceclientconfig-maxtimeinbacklogseconds
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public dynamic MaxTimeInBacklogSeconds { get; set; }
        }

        public class AsyncInferenceConfig : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// OutputConfig
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-sagemaker-inferencerouter-asyncinferenceconfig.html#cfn-sagemaker-inferencerouter-asyncinferenceconfig-outputconfig
            /// Required: True
            /// UpdateType: Mutable
            /// Type: AsyncInferenceOutputConfig
            /// </summary>
            public Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceOutputConfig OutputConfig { get; set; }
            /// <summary>
            /// ClientConfig
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-sagemaker-inferencerouter-asyncinferenceconfig.html#cfn-sagemaker-inferencerouter-asyncinferenceconfig-clientconfig
            /// Required: False
            /// UpdateType: Mutable
            /// Type: AsyncInferenceClientConfig
            /// </summary>
            public Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceClientConfig ClientConfig { get; set; }
        }

        public class AsyncInferenceNotificationConfig : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// SuccessTopic
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-sagemaker-inferencerouter-asyncinferencenotificationconfig.html#cfn-sagemaker-inferencerouter-asyncinferencenotificationconfig-successtopic
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic SuccessTopic { get; set; }
            /// <summary>
            /// ErrorTopic
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-sagemaker-inferencerouter-asyncinferencenotificationconfig.html#cfn-sagemaker-inferencerouter-asyncinferencenotificationconfig-errortopic
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic ErrorTopic { get; set; }
        }

        public class AsyncInferenceOutputConfig : Humidifier.Base.BaseSubResource, IHaveKmsKeyId, IHaveS3OutputPath
        {
            /// <summary>
            /// KmsKeyId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-sagemaker-inferencerouter-asyncinferenceoutputconfig.html#cfn-sagemaker-inferencerouter-asyncinferenceoutputconfig-kmskeyid
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic KmsKeyId { get; set; }
            /// <summary>
            /// NotificationConfig
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-sagemaker-inferencerouter-asyncinferenceoutputconfig.html#cfn-sagemaker-inferencerouter-asyncinferenceoutputconfig-notificationconfig
            /// Required: False
            /// UpdateType: Mutable
            /// Type: AsyncInferenceNotificationConfig
            /// </summary>
            public Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceNotificationConfig NotificationConfig { get; set; }
            /// <summary>
            /// S3OutputPath
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-sagemaker-inferencerouter-asyncinferenceoutputconfig.html#cfn-sagemaker-inferencerouter-asyncinferenceoutputconfig-s3outputpath
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic S3OutputPath { get; set; }
            /// <summary>
            /// S3FailurePath
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-sagemaker-inferencerouter-asyncinferenceoutputconfig.html#cfn-sagemaker-inferencerouter-asyncinferenceoutputconfig-s3failurepath
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic S3FailurePath { get; set; }
        }

        public class Destination : Humidifier.Base.BaseSubResource, IHaveResourceArn
        {
            /// <summary>
            /// ResourceArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-sagemaker-inferencerouter-destination.html#cfn-sagemaker-inferencerouter-destination-resourcearn
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic ResourceArn { get; set; }
        }

        public class RoutingTarget : Humidifier.Base.BaseSubResource, IHaveName
        {
            /// <summary>
            /// AsyncInferenceConfig
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-sagemaker-inferencerouter-routingtarget.html#cfn-sagemaker-inferencerouter-routingtarget-asyncinferenceconfig
            /// Required: False
            /// UpdateType: Mutable
            /// Type: AsyncInferenceConfig
            /// </summary>
            public Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceConfig AsyncInferenceConfig { get; set; }
            /// <summary>
            /// RoutingPreference
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-sagemaker-inferencerouter-routingtarget.html#cfn-sagemaker-inferencerouter-routingtarget-routingpreference
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic RoutingPreference { get; set; }
            /// <summary>
            /// Destinations
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-sagemaker-inferencerouter-routingtarget.html#cfn-sagemaker-inferencerouter-routingtarget-destinations
            /// Required: True
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: Destination
            /// </summary>
            public List<Humidifier.SageMaker.InferenceRouterTypes.Destination> Destinations { get; set; }
            /// <summary>
            /// Name
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-sagemaker-inferencerouter-routingtarget.html#cfn-sagemaker-inferencerouter-routingtarget-name
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Name { get; set; }
        }
    }
}