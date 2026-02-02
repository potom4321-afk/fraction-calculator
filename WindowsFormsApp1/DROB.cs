using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    internal class DROB
    {
        int chisl;
        int znam;
        public DROB(int chisl, int znam)
        {
            this.chisl = chisl;
            this.znam = znam;
        }
        public static DROB operator + (DROB a ,DROB b)
        {
            return new DROB((a.chisl * b.znam) + (b.chisl * a.znam),b.znam * a.znam);

        }
        public static DROB operator -(DROB a, DROB b)
        {
            return new DROB((a.chisl * b.znam) - (b.chisl * a.znam), b.znam * a.znam);

        }
        public static DROB operator *(DROB a, DROB b)
        {
            return new DROB(a.chisl * b.chisl,a.znam * b.znam);
        }
        public static DROB operator /(DROB a, DROB b)
        {
            return new DROB(a.chisl * b.znam, a.znam * b.chisl);
        }
        public override string ToString()
        {
            return (chisl + "/" + znam);
        }
    }
}
