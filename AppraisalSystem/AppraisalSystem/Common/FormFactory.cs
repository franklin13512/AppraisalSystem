using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppraisalSystem.Common
{
    public class FormFactory<T>
    {
        private static FormUserManager TheFormUserManager;
        private static FormBaseManager TheFormBase;
        private static FormNone TheFormNone;

        private static Form TheForm;
        private static List<Form> TheForms = new List<Form>();

        public static Form CreateForm(int TheIndex)
        {
            HideFormAll();
            switch (TheIndex)
            {
                case 0:
                    if (TheFormUserManager == null)
                    {
                        TheFormUserManager = new FormUserManager();
                        TheForms.Add(TheFormUserManager);
                    }
                    TheForm = TheFormUserManager;
                    break;
                case 1:
                    if (TheFormBase == null)
                    {
                        TheFormBase = new FormBaseManager();
                        TheForms.Add(TheFormBase);
                    }

                    TheForm = TheFormBase;
                    break;
                default:
                    if (TheFormNone == null)
                    {
                        TheFormNone = new FormNone();
                        TheForms.Add(TheFormNone);
                    }

                    TheForm = TheFormNone;
                    break;
            }
            return TheForm;
        }

        private static List<Type> TheTypes;
        static FormFactory() 
        {
            Assembly TheAss = Assembly.LoadFrom("AppraisalSystem.exe");
            TheTypes = TheAss.GetTypes().ToList();
        }

        public static Form CreateForm(string FormName)
        {

            HideFormAll();
            Form TheForm = TheForms.Find(m => m.Name == FormName);
            if (TheForm == null)
            {
                Type TheType = TheTypes.Find(m => m.Name == FormName);
                TheForm = (Form)Activator.CreateInstance(TheType);
                TheForms.Add(TheForm);
            }

            return TheForm;
        }

        public static void HideFormAll()
        {
            foreach (var form in TheForms)
            {
                form.Hide();
            }
        }
    }
}
