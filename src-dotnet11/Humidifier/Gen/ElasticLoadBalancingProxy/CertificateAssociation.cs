namespace Humidifier.ElasticLoadBalancingProxy
{
    using global::System.Collections.Generic;

    public class CertificateAssociation : Humidifier.Base.BaseResource, IHaveProxyArn, IHaveCertificateArn
    {
        public class Attributes
        {
            public static string Status =  "Status" ;
            public static string ProxyName =  "ProxyName" ;
            public static string ProxyId =  "ProxyId" ;
            public static string CertificateId =  "CertificateId" ;
            public static string CreatedAt =  "CreatedAt" ;
            public static string Arn =  "Arn" ;
        }

        public override string AWSTypeName { get => AWS.ElasticLoadBalancingProxy.CertificateAssociation; }

        /// <summary>
        /// ProxyArn
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-elasticloadbalancingproxy-certificateassociation.html#cfn-elasticloadbalancingproxy-certificateassociation-proxyarn
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? ProxyArn { get; set; }

        /// <summary>
        /// CertificateArn
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-elasticloadbalancingproxy-certificateassociation.html#cfn-elasticloadbalancingproxy-certificateassociation-certificatearn
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? CertificateArn { get; set; }
    }
}