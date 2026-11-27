using System;
using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.ShatalovAE.Sprint2.Task7.V10.Lib
{
    public class DataService : ISprint2Task7V10
    {
        public bool CheckDotInShadedArea(double x, double y)
        {
            if ((y >= Math.Pow(x, 2) - 2) && !(y > x && y > -x))
            {
                return true;
            }
            return false;
        }
    }
}
