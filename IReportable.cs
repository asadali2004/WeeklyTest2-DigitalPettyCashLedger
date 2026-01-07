using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalPettyCashLedger
{
    // The IReportable interface defines a contract for generating summary reports.
    public interface IReportable
    {
        string GetSummary();
    }
}
