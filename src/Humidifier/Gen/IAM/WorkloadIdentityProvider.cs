namespace Humidifier.IAM
{
    using global::System.Collections.Generic;
    using WorkloadIdentityProviderTypes;

    public class WorkloadIdentityProvider : Humidifier.Base.BaseResource, IHaveTags, IHaveDescription, IHavePolicyDocument, IHaveProviderName, IHaveScheme
    {
        public class Attributes
        {
            public static string ProviderId =  "ProviderId" ;
            public static string Verifiers =  "Verifiers" ;
            public static string Arn =  "Arn" ;
        }

        public override string AWSTypeName { get => AWS.IAM.WorkloadIdentityProvider; }
        /// <summary>
        /// ProviderName
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-workloadidentityprovider.html#cfn-iam-workloadidentityprovider-providername
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        public dynamic ProviderName { get; set; }
        /// <summary>
        /// OutboundSigners
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-workloadidentityprovider.html#cfn-iam-workloadidentityprovider-outboundsigners
        /// Required: False
        /// UpdateType: Mutable
        /// Type: OutboundSigners
        /// </summary>
        public Humidifier.IAM.WorkloadIdentityProviderTypes.OutboundSigners OutboundSigners { get; set; }
        /// <summary>
        /// Description
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-workloadidentityprovider.html#cfn-iam-workloadidentityprovider-description
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        public dynamic Description { get; set; }

        /// <summary>
        /// Scheme
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-workloadidentityprovider.html#cfn-iam-workloadidentityprovider-scheme
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: Json
        /// </summary>
        [Required]
        public dynamic Scheme { get; set; }
        /// <summary>
        /// ResourceScope
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-workloadidentityprovider.html#cfn-iam-workloadidentityprovider-resourcescope
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        public dynamic ResourceScope { get; set; }
        /// <summary>
        /// WorkloadIdentityDomain
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-workloadidentityprovider.html#cfn-iam-workloadidentityprovider-workloadidentitydomain
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        public dynamic WorkloadIdentityDomain { get; set; }
        /// <summary>
        /// PolicyDocument
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-workloadidentityprovider.html#cfn-iam-workloadidentityprovider-policydocument
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: Json
        /// </summary>
        public dynamic PolicyDocument { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-workloadidentityprovider.html#cfn-iam-workloadidentityprovider-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public List<Humidifier.Tag> Tags { get; set; }
    }

    namespace WorkloadIdentityProviderTypes
    {
        public class JwtVerifier : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// JwksUri
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-workloadidentityprovider-jwtverifier.html#cfn-iam-workloadidentityprovider-jwtverifier-jwksuri
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic JwksUri { get; set; }
            /// <summary>
            /// OidcIssuerUri
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-workloadidentityprovider-jwtverifier.html#cfn-iam-workloadidentityprovider-jwtverifier-oidcissueruri
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic OidcIssuerUri { get; set; }
            /// <summary>
            /// OidcDiscoveryUri
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-workloadidentityprovider-jwtverifier.html#cfn-iam-workloadidentityprovider-jwtverifier-oidcdiscoveryuri
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic OidcDiscoveryUri { get; set; }
        }

        public class OutboundSigners : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// X509
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-workloadidentityprovider-outboundsigners.html#cfn-iam-workloadidentityprovider-outboundsigners-x509
            /// Required: False
            /// UpdateType: Mutable
            /// Type: X509
            /// </summary>
            public Humidifier.IAM.WorkloadIdentityProviderTypes.X509 X509 { get; set; }
        }

        public class Verifiers : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// JWT
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-workloadidentityprovider-verifiers.html#cfn-iam-workloadidentityprovider-verifiers-jwt
            /// Required: False
            /// UpdateType: Mutable
            /// Type: JwtVerifier
            /// </summary>
            public Humidifier.IAM.WorkloadIdentityProviderTypes.JwtVerifier JWT { get; set; }
            /// <summary>
            /// X509
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-workloadidentityprovider-verifiers.html#cfn-iam-workloadidentityprovider-verifiers-x509
            /// Required: False
            /// UpdateType: Mutable
            /// Type: X509Verifier
            /// </summary>
            public Humidifier.IAM.WorkloadIdentityProviderTypes.X509Verifier X509 { get; set; }
        }

        public class X509 : Humidifier.Base.BaseSubResource, IHaveEnabled
        {
            /// <summary>
            /// Signers
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-workloadidentityprovider-x509.html#cfn-iam-workloadidentityprovider-x509-signers
            /// Required: True
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: X509Signer
            /// </summary>
            public List<Humidifier.IAM.WorkloadIdentityProviderTypes.X509Signer> Signers { get; set; }
            /// <summary>
            /// Enabled
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-workloadidentityprovider-x509.html#cfn-iam-workloadidentityprovider-x509-enabled
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Boolean
            /// </summary>
            public dynamic Enabled { get; set; }
        }

        public class X509Signer : Humidifier.Base.BaseSubResource, IHaveAccountId, IHaveKeyAlgorithm
        {
            /// <summary>
            /// AccountId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-workloadidentityprovider-x509signer.html#cfn-iam-workloadidentityprovider-x509signer-accountid
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic AccountId { get; set; }
            /// <summary>
            /// SigningDelayInHours
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-workloadidentityprovider-x509signer.html#cfn-iam-workloadidentityprovider-x509signer-signingdelayinhours
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public dynamic SigningDelayInHours { get; set; }
            /// <summary>
            /// CertificateAuthorityId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-workloadidentityprovider-x509signer.html#cfn-iam-workloadidentityprovider-x509signer-certificateauthorityid
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic CertificateAuthorityId { get; set; }
            /// <summary>
            /// KeyAlgorithm
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-workloadidentityprovider-x509signer.html#cfn-iam-workloadidentityprovider-x509signer-keyalgorithm
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic KeyAlgorithm { get; set; }
        }

        public class X509Verifier : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// BundleEndpointUrl
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-workloadidentityprovider-x509verifier.html#cfn-iam-workloadidentityprovider-x509verifier-bundleendpointurl
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic BundleEndpointUrl { get; set; }
        }
    }
}