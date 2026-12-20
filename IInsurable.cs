using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_04
{
    internal interface IInsurable
    {
        // 5) Create IInsurable
        // An interface containing:
        //      decimal CalculateInsurance();
        //
        //   Class                   Insurance
        //   StandardShipment        5%  of EstimatedCost
        //   ExpressShipment         8%  of EstimatedCost
        //   InternationalShipment   12% of EstimatedCost

        decimal CalculateInsurance();
    }
}