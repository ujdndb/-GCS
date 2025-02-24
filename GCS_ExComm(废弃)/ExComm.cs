using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GCS_ExComm;

namespace GCS_ExComm
{
    public class ExComm
    {
        private CabinetComm _cabinetComm = null;
        public ExComm()
        {
            _cabinetComm = new CabinetComm();


        }
        public CabinetComm Cabinet { get => _cabinetComm; }
    }


}
