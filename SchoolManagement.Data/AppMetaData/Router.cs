namespace SchoolManagement.Data.AppMetaData
{
    public static class Router
    {
        public const string singleRoot = "/{id}";
        public const string root = "Api";
        public const string version = "V1";
        public const string Rule = root + "/" + version + "/";

        public static class StudentRouting
        {
            public const string prefix = Rule + "Student";
            public const string List = prefix + "/List";
            public const string GetByID = prefix + singleRoot;
            public const string Create = prefix + "/Create";
            public const string Edit = prefix + "/Edit";
            public const string Delete = prefix + "/{id}";
            public const string Paginated = prefix + "/Paginated";

        }

    }
}
