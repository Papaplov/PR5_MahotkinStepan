using PR5_MahotkinStepan.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PR5_MahotkinStepan
{
    public class helper
    {
        private static BazaDannihEntities _context;

        public static BazaDannihEntities GetContext()
        {
            if (_context == null)
                _context = new BazaDannihEntities();
            return _context;
        }

        public void AddUser(Users user)
        {
            var db = GetContext();
            db.Users.Add(user);
            db.SaveChanges();
        }


        public void RegisterUserAndClient(Users user, Client client)
        {
            var db = GetContext();


            db.Users.Add(user);


            client.Users = user;

            db.Client.Add(client);

            db.SaveChanges();
        }
    }
}
