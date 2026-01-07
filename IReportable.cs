using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalPettyCashLedger
{
    /// <summary>
    /// Defines a contract for objects that can provide a textual summary of their state or contents.
    /// </summary>
    /// <remarks>Implementations should return a concise, human-readable description that represents the
    /// object's key information. This interface is typically used to enable reporting or logging functionality across
    /// diverse object types.</remarks>
    public interface IReportable
    {
        string GetSummary();
    }
}
