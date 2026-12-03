namespace Humidifier.AmplifyGen3
{
    using global::System.Collections.Generic;

    public class IntegrationConnection : Humidifier.Base.BaseResource, IHaveIntegrationArn, IHaveEnvironmentArn
    {
        public class Attributes
        {
            public static string ConnectionId =  "ConnectionId" ;
            public static string IntegrationName =  "IntegrationName" ;
            public static string CreatedAt =  "CreatedAt" ;
        }

        public override string AWSTypeName { get => AWS.AmplifyGen3.IntegrationConnection; }

        /// <summary>
        /// IntegrationArn
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-amplifygen3-integrationconnection.html#cfn-amplifygen3-integrationconnection-integrationarn
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? IntegrationArn { get; set; }

        /// <summary>
        /// EnvironmentArn
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-amplifygen3-integrationconnection.html#cfn-amplifygen3-integrationconnection-environmentarn
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? EnvironmentArn { get; set; }
    }
}