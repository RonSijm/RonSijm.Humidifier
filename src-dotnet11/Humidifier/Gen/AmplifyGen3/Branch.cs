namespace Humidifier.AmplifyGen3
{
    using global::System.Collections.Generic;
    using BranchTypes;

    public class Branch : Humidifier.Base.BaseResource
    {
        public class Attributes
        {
            public static string BranchArn =  "BranchArn" ;
            public static string EnvironmentName =  "EnvironmentName" ;
            public static string GitBranchName =  "GitBranchName" ;
            public static string SourceBranch =  "SourceBranch" ;
            public static string CreatedAt =  "CreatedAt" ;
            public static string BranchName =  "BranchName" ;
            public static string Tags =  "Tags" ;
            public static string AppName =  "AppName" ;
        }

        public override string AWSTypeName { get => AWS.AmplifyGen3.Branch; }
    }

    namespace BranchTypes
    {
        public class RestoreSourceBranch : Humidifier.Base.BaseSubResource, IHaveRestoreToTime, IHaveSourceBranchArn, IHaveSourceBranchName
        {
            /// <summary>
            /// RestoreToTime
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-branch-restoresourcebranch.html#cfn-amplifygen3-branch-restoresourcebranch-restoretotime
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? RestoreToTime { get; set; }
            /// <summary>
            /// SourceBranchArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-branch-restoresourcebranch.html#cfn-amplifygen3-branch-restoresourcebranch-sourcebrancharn
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? SourceBranchArn { get; set; }
            /// <summary>
            /// SourceBranchName
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-branch-restoresourcebranch.html#cfn-amplifygen3-branch-restoresourcebranch-sourcebranchname
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? SourceBranchName { get; set; }
        }
    }
}