using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sensor4U_Backend
{
    internal class SensorDataList
    {
        List<double[]> data = new List<double[]>();

        public void AddNewData(double[] data)
        {
            this.data.Add(data);
        }
        
    }
}
