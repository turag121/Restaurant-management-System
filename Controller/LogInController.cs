using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FoodDeliverySystem.Model;

namespace FoodDeliverySystem.Controller
{
    public class LogInController
    {
        public void AddLogIn(LogIn login)
        {
            LogIns l = new LogIns();
            l.AddLogIn(login);
        }

        public LogIn SearchLogIn(string logId)
        {
            LogIns ls = new LogIns();
            LogIn lg = ls.SearchLogIn (logId  );
            return lg;
        }

        public void UpdateLogIn(LogIn login)
        {
            LogIns lg = new LogIns();
            lg.UpdateLogIn(login);
        }

        public void DeleteLogIn(string logId)
        {
            LogIns lg = new LogIns ();
            lg.DeleteLogIn(logId);
        }
    }
}
