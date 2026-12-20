using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_04
{
    internal interface ITrackable
    {
        // 4) Create ITrackable
        // An interface containing:
        //      string GetTrackingStatus();
        // Every shipment type implements this interface. Example outputs:
        //   - Shipment SH001 is Ready.
        //   - Shipment SH002 is Out for Delivery.
        //   - Shipment SH003 has been Delivered.

        string GetTrackingStatus();
    }
}