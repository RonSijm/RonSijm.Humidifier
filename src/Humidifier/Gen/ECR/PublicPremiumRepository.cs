namespace Humidifier.ECR
{
    using global::System.Collections.Generic;
    using PublicPremiumRepositoryTypes;

    public class PublicPremiumRepository : Humidifier.Base.BaseResource, IHaveTags, IHaveState, IHaveRepositoryName, IHaveRepositoryPolicyText
    {
        public class Attributes
        {
            public static string RepositoryUri =  "RepositoryUri" ;
            public static string Arn =  "Arn" ;
        }

        public override string AWSTypeName { get => AWS.ECR.PublicPremiumRepository; }

        /// <summary>
        /// MarketplaceProducts
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-ecr-publicpremiumrepository.html#cfn-ecr-publicpremiumrepository-marketplaceproducts
        /// Required: True
        /// UpdateType: Mutable
        /// Type: List
        /// PrimitiveItemType: String
        /// </summary>
        [Required]
        public dynamic MarketplaceProducts { get; set; }
        /// <summary>
        /// State
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-ecr-publicpremiumrepository.html#cfn-ecr-publicpremiumrepository-state
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public dynamic State { get; set; }
        /// <summary>
        /// RepositoryPolicyText
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-ecr-publicpremiumrepository.html#cfn-ecr-publicpremiumrepository-repositorypolicytext
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: Json
        /// </summary>
        public dynamic RepositoryPolicyText { get; set; }

        /// <summary>
        /// RepositoryName
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-ecr-publicpremiumrepository.html#cfn-ecr-publicpremiumrepository-repositoryname
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public dynamic RepositoryName { get; set; }
        /// <summary>
        /// RepositoryCatalogData
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-ecr-publicpremiumrepository.html#cfn-ecr-publicpremiumrepository-repositorycatalogdata
        /// Required: False
        /// UpdateType: Mutable
        /// Type: RepositoryCatalogData
        /// </summary>
        public Humidifier.ECR.PublicPremiumRepositoryTypes.RepositoryCatalogData RepositoryCatalogData { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-ecr-publicpremiumrepository.html#cfn-ecr-publicpremiumrepository-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public List<Humidifier.Tag> Tags { get; set; }
    }

    namespace PublicPremiumRepositoryTypes
    {
        public class RepositoryCatalogData : Humidifier.Base.BaseSubResource, IHaveRepositoryDescription, IHaveArchitectures
        {
            /// <summary>
            /// AboutText
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-ecr-publicpremiumrepository-repositorycatalogdata.html#cfn-ecr-publicpremiumrepository-repositorycatalogdata-abouttext
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic AboutText { get; set; }
            /// <summary>
            /// OperatingSystems
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-ecr-publicpremiumrepository-repositorycatalogdata.html#cfn-ecr-publicpremiumrepository-repositorycatalogdata-operatingsystems
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public dynamic OperatingSystems { get; set; }
            /// <summary>
            /// Categories
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-ecr-publicpremiumrepository-repositorycatalogdata.html#cfn-ecr-publicpremiumrepository-repositorycatalogdata-categories
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public dynamic Categories { get; set; }
            /// <summary>
            /// UsageText
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-ecr-publicpremiumrepository-repositorycatalogdata.html#cfn-ecr-publicpremiumrepository-repositorycatalogdata-usagetext
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic UsageText { get; set; }
            /// <summary>
            /// RepositoryDescription
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-ecr-publicpremiumrepository-repositorycatalogdata.html#cfn-ecr-publicpremiumrepository-repositorycatalogdata-repositorydescription
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic RepositoryDescription { get; set; }
            /// <summary>
            /// Architectures
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-ecr-publicpremiumrepository-repositorycatalogdata.html#cfn-ecr-publicpremiumrepository-repositorycatalogdata-architectures
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public dynamic Architectures { get; set; }
        }
    }
}