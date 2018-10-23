using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Linq;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Web.Security;

namespace IP_Web.Models
{
    public sealed class Singleton
    {
        private static readonly Singleton instance = new Singleton();

        // Explicit static constructor to tell C# compiler
        // not to mark type as beforefieldinit
        static Singleton()
        {
        }

        private Singleton()
        {
            UserSignin = new Dictionary<string, string>();
        }

        public static Singleton Instance
        {
            get
            {
                return instance;
            }
        }

        public string SiteType { get; set; }
        public Dictionary<string, string> UserSignin;

        public void Add(string User, string Type)
        {
            if (!UserSignin.ContainsKey(User))
                UserSignin.Add(User, Type);
            else
                UserSignin[User] = Type;
        }

        public void Remove(string User)
        {
            if (UserSignin.ContainsKey(User))
                UserSignin.Remove(User);
        }
    }

    //interface ICustomPrincipal : IPrincipal
    //{
    //    string UserId { get; set; }
    //    string UserName { get; set; }
    //    string UserGroup { get; set; }
    //    string WebSiteType { get; set; }

    //}
    //public class CustomPrincipal : ICustomPrincipal
    //{
    //    public IIdentity Identity { get; private set; }
    //    public bool IsInRole(string role) { return false; }

    //    public CustomPrincipal(string email)
    //    {
    //        this.Identity = new GenericIdentity(email);
    //    }
    //    public string UserId { get; set; }
    //    public string UserName { get; set; }
    //    public string UserGroup { get; set; }
    //    public string WebSiteType { get; set; }
    //}
    public class CustomPrincipalSerializeModel
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string UserGroup { get; set; }
        public string WebSiteType { get; set; }
    }

    public class RandomPassword
    {
        private RNGCryptoServiceProvider rngp = new RNGCryptoServiceProvider();
        private byte[] rb = new byte[4];

        /// <summary>
        /// 產生一個非負數的亂數
        /// </summary>
        private int Next()
        {
            rngp.GetBytes(rb);
            int value = BitConverter.ToInt32(rb, 0);
            if (value < 0) value = -value;
            return value;
        }

        /// <summary>
        /// 產生一個非負數且最大值 max 以下的亂數
        /// </summary>
        /// <param name="max">最大值</param>
        private int Next(int max)
        {
            rngp.GetBytes(rb);
            int value = BitConverter.ToInt32(rb, 0);
            value = value % (max + 1);
            if (value < 0) value = -value;
            return value;
        }

        /// <summary>
        /// 產生一個非負數且最小值在 min 以上最大值在 max 以下的亂數
        /// </summary>
        /// <param name="min">最小值</param>
        /// <param name="max">最大值</param>
        private int Next(int min, int max)
        {
            int value = Next(max - min) + min;
            return value;
        }

        public string GetRandomPassword(int length)
        {
            StringBuilder sb = new StringBuilder();
            char[] chars = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();
            for (int i = 0; i < length; i++)
            {
                sb.Append(chars[this.Next(chars.Length - 1)]);
            }
            string Password = sb.ToString();
            return Password;
        }
    }

    public class RoleAttribute
    {
        public const string Administrator = "Administrator";
        public const string Guest = "Guest";
        public const string MinistryofEducation = "MinistryofEducation";
    }

    public class UserInfo
    {
        private string userKey;
        private decimal userSerialKey;
        private string userID;
        private string userName;
        private DataSet dsFunction;

        public string UserKey
        {
            get { return userKey; }
            set { userKey = value; }
        }

        public decimal UserSerialKey
        {
            get { return userSerialKey; }
            set { userSerialKey = value; }
        }

        public string UserID
        {
            get { return userID; }
            set { userID = value; }
        }

        public string UserName
        {
            get { return userName; }
            set { userName = value; }
        }

        public void ChangePassword(string oldPassword, string newPassword)
        {
        }

        public DataTable GrantedFunction
        {
            get
            {
                if (dsFunction == null)
                {
                    FetchFunction();
                }

                return dsFunction.Tables["GRANTED_FUNCTION"];
            }
        }

        public DataTable AllFunction
        {
            get
            {
                if (dsFunction == null)
                    FetchFunction();
                return dsFunction.Tables["ALL_FUNCTION"];
            }
        }

        private void FetchFunction()
        {
        }
    }

    public class UserObj
    {
        public string USER_ID { get; set; }
        public string USER_NAME { get; set; }
        public string PASSWORD { get; set; }
        public string E_MAIL { get; set; }
    }

    public class uUser
    {
        private List<RptUser> usersTable;
        private DataContext context;

        public uUser()
        {
            DataTable dtUser = Client.ActiveucClient.GetDataReader(@"SELECT U.*,UG.USER_GROUP_NAME
FROM SYS_RPT_USER U
INNER JOIN SYS_RPT_USER_USER_GROUP UUG ON UUG.USER_KEY=U.USER_KEY
INNER JOIN SYS_RPT_USER_GROUP UG ON UUG.USER_GROUP_KEY=UG.USER_GROUP_KEY
WHERE U.ACTIVE='Y' ");
            List<RptUser> userList = QueryModelHelper<RptUser>.GetModel(new RptUser(), dtUser);
            usersTable = userList;
        }

        public RptUser GetUserObjByUserName(string userName, string passWord)
        {
            RptUser user = usersTable.SingleOrDefault(u => u.USER_ID == userName && u.PASSWORD == passWord);
            return user;
        }

        public RptUser GetUserObjByUserName(string userName)
        {
            RptUser user = usersTable.SingleOrDefault(u => u.USER_ID == userName);
            return user;
        }

        public IEnumerable<RptUser> GetAllUsers()
        {
            return usersTable.AsEnumerable();
        }

        public int RegisterUser(UserObj userObj)
        {
            //UserObj user = new UserObj();
            //user.UserName = userObj.UserName;
            //user.Password = userObj.Password;
            //user.UserEmailAddress = userObj.UserEmailAddress;

            //usersTable.InsertOnSubmit(user);
            //context.SubmitChanges();

            //return user.UserID;
            return 0;
        }
    }

    public class YuntechMembershipProvider : MembershipProvider
    {
        public override string ApplicationName
        {
            get
            {
                throw new NotImplementedException();
            }
            set
            {
                throw new NotImplementedException();
            }
        }

        public override bool ChangePassword(string username, string oldPassword, string newPassword)
        {
            throw new NotImplementedException();
        }

        public override bool ChangePasswordQuestionAndAnswer(string username, string password, string newPasswordQuestion, string newPasswordAnswer)
        {
            throw new NotImplementedException();
        }

        public override MembershipUser CreateUser(string username, string password, string email, string passwordQuestion, string passwordAnswer, bool isApproved, object providerUserKey, out MembershipCreateStatus status)
        {
            throw new NotImplementedException();
        }

        public override bool DeleteUser(string username, bool deleteAllRelatedData)
        {
            throw new NotImplementedException();
        }

        public override bool EnablePasswordReset
        {
            get { throw new NotImplementedException(); }
        }

        public override bool EnablePasswordRetrieval
        {
            get { throw new NotImplementedException(); }
        }

        public override MembershipUserCollection FindUsersByEmail(string emailToMatch, int pageIndex, int pageSize, out int totalRecords)
        {
            throw new NotImplementedException();
        }

        public override MembershipUserCollection FindUsersByName(string usernameToMatch, int pageIndex, int pageSize, out int totalRecords)
        {
            throw new NotImplementedException();
        }

        public override MembershipUserCollection GetAllUsers(int pageIndex, int pageSize, out int totalRecords)
        {
            throw new NotImplementedException();
        }

        public override int GetNumberOfUsersOnline()
        {
            throw new NotImplementedException();
        }

        public override string GetPassword(string username, string answer)
        {
            throw new NotImplementedException();
        }

        public override MembershipUser GetUser(string username, bool userIsOnline)
        {
            uUser userRep = new uUser();
            RptUser user = userRep.GetAllUsers().SingleOrDefault(u => u.USER_ID == username);
            if (user != null)
            {
                MembershipUser memUser = new MembershipUser("CustomMembershipProvider", username, user.USER_NAME, user.E_MAIL,
                                                            string.Empty, string.Empty,
                                                            true, false, DateTime.MinValue,
                                                            DateTime.MinValue,
                                                            DateTime.MinValue,
                                                            DateTime.Now, DateTime.Now);
                return memUser;
            }
            return null;
        }

        public override MembershipUser GetUser(object providerUserKey, bool userIsOnline)
        {
            throw new NotImplementedException();
        }

        public override string GetUserNameByEmail(string email)
        {
            throw new NotImplementedException();
        }

        public override int MaxInvalidPasswordAttempts
        {
            get { throw new NotImplementedException(); }
        }

        public override int MinRequiredNonAlphanumericCharacters
        {
            get { throw new NotImplementedException(); }
        }

        public override int MinRequiredPasswordLength
        {
            get { return 7; }
        }

        public override int PasswordAttemptWindow
        {
            get { throw new NotImplementedException(); }
        }

        public override MembershipPasswordFormat PasswordFormat
        {
            get { throw new NotImplementedException(); }
        }

        public override string PasswordStrengthRegularExpression
        {
            get { throw new NotImplementedException(); }
        }

        public override bool RequiresQuestionAndAnswer
        {
            get { throw new NotImplementedException(); }
        }

        public override bool RequiresUniqueEmail
        {
            get { return false; }
        }

        public override string ResetPassword(string username, string answer)
        {
            throw new NotImplementedException();
        }

        public override bool UnlockUser(string userName)
        {
            throw new NotImplementedException();
        }

        public override void UpdateUser(MembershipUser user)
        {
            throw new NotImplementedException();
        }

        public override bool ValidateUser(string username, string password)
        {
            string sha1Pswd = GetMD5Hash(password);
            uUser user = new uUser();
            RptUser userObj = user.GetUserObjByUserName(username, password);
            if (userObj != null)
                return true;
            return false;
        }

        public static string GetMD5Hash(string value)
        {
            MD5 md5Hasher = MD5.Create();
            byte[] data = md5Hasher.ComputeHash(Encoding.Default.GetBytes(value));
            StringBuilder sBuilder = new StringBuilder();
            for (int i = 0; i < data.Length; i++)
            {
                sBuilder.Append(data[i].ToString("x2"));
            }
            return sBuilder.ToString();
        }
    }

    public class YuntechRoleProvider : RoleProvider
    {
        public override void AddUsersToRoles(string[] usernames, string[] roleNames)
        {
            throw new NotImplementedException();
        }

        public override string ApplicationName
        {
            get
            {
                throw new NotImplementedException();
            }
            set
            {
                throw new NotImplementedException();
            }
        }

        public override void CreateRole(string roleName)
        {
            throw new NotImplementedException();
        }

        public override bool DeleteRole(string roleName, bool throwOnPopulatedRole)
        {
            throw new NotImplementedException();
        }

        public override string[] FindUsersInRole(string roleName, string usernameToMatch)
        {
            throw new NotImplementedException();
        }

        public override string[] GetAllRoles()
        {
            throw new NotImplementedException();
        }

        public override string[] GetRolesForUser(string username)
        {
            List<string> Roles = new List<string>();
            string Sql = string.Format(@"SELECT  UG.USER_GROUP_ID
FROM SYS_RPT_USER_USER_GROUP UUG
LEFT JOIN SYS_RPT_USER_GROUP UG ON UUG.USER_GROUP_KEY=UG.USER_GROUP_KEY
LEFT JOIN SYS_RPT_USER U ON UUG.USER_KEY=U.USER_KEY
WHERE U.USER_KEY='{0}'", username);
            DataTable Dt = Client.ActiveucClient.GetDataReader(Sql);
            if (Dt.Rows.Count == 0)
                return new string[] { };
            foreach (DataRow dr in Dt.Rows)
            {
                Roles.Add(Dt.Rows[0]["USER_GROUP_ID"].ToString());
            }
            return Roles.ToArray();
        }

        public override string[] GetUsersInRole(string roleName)
        {
            throw new NotImplementedException();
        }

        public override bool IsUserInRole(string username, string roleName)
        {
            throw new NotImplementedException();
        }

        public override void RemoveUsersFromRoles(string[] usernames, string[] roleNames)
        {
            throw new NotImplementedException();
        }

        public override bool RoleExists(string roleName)
        {
            throw new NotImplementedException();
        }
    }

    public interface IAuthenticationService
    {
        void Authenticate(string userName, string password);// Authenticates against a user directory

        void FindUser(string userName);// Ascertains whether a user is contained in a user directory
    }

    public interface IUserData
    {
        string Email { get; }
        string ID { get; }
        string Name { get; }
        string GroupName { get; }
        string Roles { get; set; }

        string ToString();
    }

    public interface ICurrentUserCookieMgr
    {
        void CreateUserCookie(string userName, IUserData userData);

        bool HttpOnly { get; set; }

        void RemoveUserCookie();
    }

    public interface IHumsPrincipal
    {
        IIdentity Identity { get; }

        bool IsInRole(string role);

        IUserData UserData { get; }
        string UserName { get; }
    }

    public interface ICurrentUserMgr
    {
    }

    public class UserData : IUserData
    {
        public UserData(string ID, string Name, string Email, string GroupName)
        {
            this._ID = ID;
            this._Name = Name;
            this._Email = Email;
            this._GroupName = GroupName;
        }

        private string _Email;

        public string Email
        {
            get { return _Email; }
        }

        private string _ID;

        public string ID
        {
            get { return _ID; }
        }

        private string _Name;

        public string Name
        {
            get { return _Name; }
        }

        private string _GroupName;

        public string GroupName
        {
            get { return _GroupName; }
        }

        private string _Roles;

        public string Roles
        {
            get
            {
                return _Roles;
            }
            set
            {
                _Roles = value;
            }
        }

        public override string ToString()
        {
            string[] data = { _ID, _Name, _Email, _GroupName };
            return string.Join(",", data);
        }
    }

    public class AuthenticationService : IAuthenticationService
    {
        private ICurrentUserCookieMgr _cookieManager;

        public void Authenticate(string userName, string password)
        {
            throw new NotImplementedException();
        }

        public void FindUser(string userName)
        {
            uUser user = new uUser();
            RptUser obj = user.GetUserObjByUserName(userName);
            UserData Currentdata = new UserData(obj.USER_ID, obj.USER_NAME, obj.E_MAIL, obj.USER_GROUP_NAME);
            UPrincipal currentUser = new UPrincipal(obj.USER_NAME, Currentdata);
        }
    }

    internal interface IUPrincipal : IPrincipal
    {
        IIdentity Identity { get; }

        bool IsInRole(string role);

        IUserData UserData { get; }
        string UserName { get; }
    }

    public class UPrincipal : IUPrincipal
    {
        public UPrincipal(string Name)
        {
            this._Identity = new GenericIdentity(Name);
        }

        public UPrincipal(string Name, UserData data)
        {
            this._Identity = new GenericIdentity(Name);
            this._UserData = data;
        }

        private IIdentity _Identity;

        public IIdentity Identity
        {
            get { return _Identity; }
        }

        public bool IsInRole(string role)
        {
            if (role == _UserData.GroupName)
                return true;
            else
                return false;
        }

        private UserData _UserData;

        public IUserData UserData
        {
            get { return _UserData; }
        }

        private string _UserName;

        public string UserName
        {
            get { return _UserName; }
        }

        public override string ToString()
        {
            return _UserData.ToString();
        }
    }

    //public class AuthenticationResult
    //{
    //    public bool Authenticated {get;}// bool describing whether a user is authenticated
    //    public string ConnectionMessage {get;}// any message that comes from connecting with/ or communicating with a user directory
    //    public string SearchString {get;} // the string used to search the user directory, i.e. the username
    //    public IUserData UserData {get;}// An object containing user details gleaned from searching the user directory
    //}

    public class CurrentUserMgr : ICurrentUserMgr
    {
        private IUPrincipal _principal
        {
            get
            {
                try
                {
                    return Thread.CurrentPrincipal as UPrincipal;
                }
                catch
                {
                    return null;
                }
            }
        }

        public UPrincipal ActiveCurrentUser { get { return _principal as UPrincipal; } }

        public CurrentUserMgr()
        {
        }

        public bool IsMoeSpecial(string role)
        {
            if (_principal == null)
                return false;
            else return _principal.IsInRole("教育部特別");
        }

        public bool IsHeipTeam(string role)
        {
            if (_principal == null)
                return false;
            else return _principal.IsInRole("整合平台");
        }

        public bool IsSysAdmin(string role)
        {
            if (_principal == null)
                return false;
            else return _principal.IsInRole("sysadmin");
        }

        public bool IsLoggedIn()
        {
            try
            {
                return _principal.Identity.IsAuthenticated;
            }
            catch
            {
                return false;
            }
        }
    }
}