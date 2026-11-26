using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.SessionState;

namespace TryItWeb
{

    [Serializable]
    //class for every entry
    public class check_record
    {
        public string url { get; set; }
        public bool isValid { get; set; }
        public DateTime when { get; set; }

    }
    //cooke + session
    public class UserState
    {
        private const string cookie_name = "LastWsdlUrl";
        private const string history_key = "WsdlCheckHistory";
        private const int max_length = 500; //limit cookies to 4kb
        private const int max_hist = 10; // keep 10 most recent searches

        //saves url in a cookie that lasts 30 days
        public void save_last_url(HttpResponse response, string url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                return; //not a valid url
            }
            if (url.Length > max_length)
            {
                url = url.Substring(0, max_length);
            }
            var cookie = new HttpCookie(cookie_name, HttpUtility.UrlEncode(url));
            cookie.Expires = DateTime.Now.AddDays(30);
            cookie.HttpOnly = true;
            response.Cookies.Set(cookie);
        }

        //returns saved uurl, "" if browser has no cookie
        public string get_last_url(HttpRequest request)
        {
            HttpCookie cookie = request.Cookies[cookie_name];
            if(cookie == null)
            {
                return "";
            }
            return HttpUtility.UrlDecode(cookie.Value);
        }

        //delets cookie when expires
        public void clear_cookie(HttpResponse response)
        {
            var cookie = new HttpCookie(cookie_name, "");
            cookie.Expires = DateTime.Now.AddDays(-1);
            response.Cookies.Set(cookie);
        }

        //adds check to session's history
        public void add_check(HttpSessionState session, string url, bool isValid)
        {
            List<check_record> history_list = get_history(session);
            history_list.Insert(0, new check_record { url = url, isValid = isValid, when = DateTime.Now });
            if(history_list.Count > max_hist)
            {
                history_list.RemoveAt(history_list.Count - 1);
                
            }
            session[history_key] = history_list;
        }

        //helper function, returns session's history
        public List<check_record> get_history(HttpSessionState session)
        {
            return session[history_key] as List<check_record> ?? new List<check_record>();
        }

        public void clear_history(HttpSessionState session)
        {
            session.Remove(history_key);
        }
        

    }

}