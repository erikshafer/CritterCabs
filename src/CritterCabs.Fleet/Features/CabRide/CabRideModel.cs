// Imported from an eventmodelers.ai board by `critterstack import-event-model`.
//
// This is ordinary C# and nothing regenerates it. The segmentation an import performs is a
// set of reported guesses, so a wrong guess is a one-line edit here rather than a re-import.

using System;
using System.Collections.Generic;
using JasperFx.Events.EventModeling;
using CritterCabs.Fleet;
using CritterCabs.Fleet.CabShift;

namespace CritterCabs.Fleet.CabRide;

public class CabRideModel : EventModelDefinition
{
    public override void Configure(EventModelBuilder model)
    {
        model.InChapter("Cab ride");
        model.ForAggregate<Cab>();

        // From chapter 'Find a free cab', actor ''.
        // Dispatch asks for the free cab that has waited longest in the ride's zone, or in any zone if that one is empty. A cab that was asked already comes last, and one whose driver said no is left out.
        model.View<FreeCab>()
            .On<ShiftStarted>()
            .On<ZoneEntered>()
            .On<OfferReceived>()
            .On<OfferAccepted>()
            .On<OfferDeclined>()
            .On<CabReleased>()
            .On<CustomerDroppedOff>()
            .On<ShiftEnded>()
            .LinksToSpecification("FreeCab/finds the cab that has waited longest in the zone", new SpecificationBody
            {
                Note = "Dispatch asks for a cab in Harbour at 08:00:00. Fleet recorded each event at the time it carries",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["shiftId"] = "01a2df3f-5740-7000-8000-000000000003", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d9", ["driverNumber"] = "9", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:30:00Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("FreeCab", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["zone"] = "Harbour", ["waitingSince"] = "2027-01-04T06:00:00Z" }),
                ],
            })
            .LinksToSpecification("FreeCab/looks in the ride s own zone first", new SpecificationBody
            {
                Note = "Dispatch asks for a cab in Harbour at 08:00:00. Fleet recorded each event at the time it carries",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Airport", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["shiftId"] = "01a2df3f-5740-7000-8000-000000000003", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d9", ["driverNumber"] = "9", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:30:00Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("FreeCab", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["zone"] = "Harbour", ["waitingSince"] = "2027-01-04T06:30:00Z" }),
                ],
            })
            .LinksToSpecification("FreeCab/counts waiting from when the cab entered the zone", new SpecificationBody
            {
                Note = "Dispatch asks for a cab in Harbour at 08:00:00. Fleet recorded each event at the time it carries",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Station", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["shiftId"] = "01a2df3f-5740-7000-8000-000000000003", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d9", ["driverNumber"] = "9", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:30:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ZoneEntered") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["zone"] = "Harbour", ["enteredAt"] = "2027-01-04T07:00:00Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("FreeCab", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["zone"] = "Harbour", ["waitingSince"] = "2027-01-04T06:30:00Z" }),
                ],
            })
            .LinksToSpecification("FreeCab/counts waiting by fleet s own clock", new SpecificationBody
            {
                Note = "Dispatch asks for a cab in Harbour at 08:00:00. Fleet recorded cab 12's start at 07:00:00, though its terminal says 06:00:00, and each other event at the time it carries",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["shiftId"] = "01a2df3f-5740-7000-8000-000000000003", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d9", ["driverNumber"] = "9", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:30:00Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("FreeCab", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["zone"] = "Harbour", ["waitingSince"] = "2027-01-04T06:30:00Z" }),
                ],
            })
            .LinksToSpecification("FreeCab/counts waiting by fleet s own clock after a move", new SpecificationBody
            {
                Note = "Dispatch asks for a cab in Harbour at 08:00:00. Fleet recorded cab 12's move at 07:00:00, though its terminal says 06:10:00, and each other event at the time it carries",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Station", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["shiftId"] = "01a2df3f-5740-7000-8000-000000000003", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d9", ["driverNumber"] = "9", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:30:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ZoneEntered") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["zone"] = "Harbour", ["enteredAt"] = "2027-01-04T06:10:00Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("FreeCab", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["zone"] = "Harbour", ["waitingSince"] = "2027-01-04T06:30:00Z" }),
                ],
            })
            .LinksToSpecification("FreeCab/keeps its place when it reports the same zone again", new SpecificationBody
            {
                Note = "Dispatch asks for a cab in Harbour at 08:00:00. Fleet recorded each event at the time it carries",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["shiftId"] = "01a2df3f-5740-7000-8000-000000000003", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d9", ["driverNumber"] = "9", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:30:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ZoneEntered") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["zone"] = "Harbour", ["enteredAt"] = "2027-01-04T07:00:00Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("FreeCab", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["zone"] = "Harbour", ["waitingSince"] = "2027-01-04T06:00:00Z" }),
                ],
            })
            .LinksToSpecification("FreeCab/looks in the other zones when the zone is empty", new SpecificationBody
            {
                Note = "Dispatch asks for a cab in Harbour at 08:00:00. Fleet recorded each event at the time it carries",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Station", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["shiftId"] = "01a2df3f-5740-7000-8000-000000000003", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d9", ["driverNumber"] = "9", ["zone"] = "Airport", ["startedAt"] = "2027-01-04T06:30:00Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("FreeCab", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["zone"] = "Station", ["waitingSince"] = "2027-01-04T06:00:00Z" }),
                ],
            })
            .LinksToSpecification("FreeCab/leaves out a cab whose driver said no to this ride", new SpecificationBody
            {
                Note = "Dispatch asks for a cab in Harbour at 08:00:00. Fleet recorded each event at the time it carries. It names cab 12 as one that said no",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["shiftId"] = "01a2df3f-5740-7000-8000-000000000003", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d9", ["driverNumber"] = "9", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:30:00Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("FreeCab", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["zone"] = "Harbour", ["waitingSince"] = "2027-01-04T06:30:00Z" }),
                ],
            })
            .LinksToSpecification("FreeCab/finds no cab when the only free one said no", new SpecificationBody
            {
                Note = "Dispatch asks for a cab in Harbour at 08:00:11. Fleet recorded each event at the time it carries. It names cab 12 as asked already, and as one that said no",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferDeclined") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["declinedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("FreeCab", SpecificationReadModelShape.None, SpecificationMatchMode.Exact),
                ],
            })
            .LinksToSpecification("FreeCab/looks for a cab that was not asked yet first", new SpecificationBody
            {
                Note = "Dispatch asks for a cab in Harbour at 08:00:00. Fleet recorded each event at the time it carries. It names cab 12 as asked already",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["shiftId"] = "01a2df3f-5740-7000-8000-000000000003", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d9", ["driverNumber"] = "9", ["zone"] = "Airport", ["startedAt"] = "2027-01-04T06:30:00Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("FreeCab", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["zone"] = "Airport", ["waitingSince"] = "2027-01-04T06:30:00Z" }),
                ],
            })
            .LinksToSpecification("FreeCab/finds a cab that was asked already when no other is free", new SpecificationBody
            {
                Note = "Dispatch asks for a cab in Harbour at 08:00:36. Fleet recorded each event at the time it carries. It names cab 12 as asked already",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("FreeCab", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["zone"] = "Harbour", ["waitingSince"] = "2027-01-04T08:00:30Z" }),
                ],
            })
            .LinksToSpecification("FreeCab/finds a cab at the second its offer s time is over", new SpecificationBody
            {
                Note = "Dispatch asks for a cab in Harbour at 08:00:30. Fleet recorded each event at the time it carries. It names cab 12 as asked already",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("FreeCab", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["zone"] = "Harbour", ["waitingSince"] = "2027-01-04T08:00:30Z" }),
                ],
            })
            .LinksToSpecification("FreeCab/leaves out a cab with a ride", new SpecificationBody
            {
                Note = "Dispatch asks for a cab in Harbour at 08:00:00. Fleet recorded each event at the time it carries",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["shiftId"] = "01a2df3f-5740-7000-8000-000000000003", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d9", ["driverNumber"] = "9", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:30:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T07:59:30Z", ["offeredAt"] = "2027-01-04T07:59:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["acceptedAt"] = "2027-01-04T07:59:10Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("FreeCab", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["zone"] = "Harbour", ["waitingSince"] = "2027-01-04T06:30:00Z" }),
                ],
            })
            .LinksToSpecification("FreeCab/leaves out a cab with an open offer", new SpecificationBody
            {
                Note = "Dispatch asks for a cab in Harbour at 08:00:00. Fleet recorded each event at the time it carries",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["shiftId"] = "01a2df3f-5740-7000-8000-000000000003", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d9", ["driverNumber"] = "9", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:30:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:20Z", ["offeredAt"] = "2027-01-04T07:59:50Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("FreeCab", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["zone"] = "Harbour", ["waitingSince"] = "2027-01-04T06:30:00Z" }),
                ],
            })
            .LinksToSpecification("FreeCab/sends a cab to the back after a no or a lapse", new SpecificationBody
            {
                Note = "Dispatch asks for a cab in Harbour at 08:00:00. Fleet recorded each event at the time it carries",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["shiftId"] = "01a2df3f-5740-7000-8000-000000000003", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d9", ["driverNumber"] = "9", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:30:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T07:59:20Z", ["offeredAt"] = "2027-01-04T07:58:50Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferDeclined") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["declinedAt"] = "2027-01-04T07:59:00Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("FreeCab", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["zone"] = "Harbour", ["waitingSince"] = "2027-01-04T06:30:00Z" }),
                ],
            })
            .LinksToSpecification("FreeCab/finds a cab again after its drop off", new SpecificationBody
            {
                Note = "Dispatch asks for a cab in Harbour at 08:00:00. Fleet recorded each event at the time it carries",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2df9a-e4c0-7000-8000-0000000000f3", ["rideId"] = "01a2df9a-e4c0-7000-8000-0000000000a3", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T07:30:30Z", ["offeredAt"] = "2027-01-04T07:30:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2df9a-e4c0-7000-8000-0000000000f3", ["rideId"] = "01a2df9a-e4c0-7000-8000-0000000000a3", ["acceptedAt"] = "2027-01-04T07:30:10Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2df9a-e4c0-7000-8000-0000000000a3", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T07:30:11Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CustomerPickedUp") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2df9a-e4c0-7000-8000-0000000000a3", ["pickedUpAt"] = "2027-01-04T07:35:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CustomerDroppedOff") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2df9a-e4c0-7000-8000-0000000000a3", ["droppedOffAt"] = "2027-01-04T07:50:00Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("FreeCab", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["zone"] = "Harbour", ["waitingSince"] = "2027-01-04T07:50:00Z" }),
                ],
            })
            .LinksToSpecification("FreeCab/counts waiting by fleet s own clock after a drop off", new SpecificationBody
            {
                Note = "Dispatch asks for a cab in Harbour at 08:00:00. Fleet recorded cab 12's drop-off at 07:50:00, though its terminal says 06:20:00, and each other event at the time it carries",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["shiftId"] = "01a2df3f-5740-7000-8000-000000000003", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d9", ["driverNumber"] = "9", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:30:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2df9a-e4c0-7000-8000-0000000000f3", ["rideId"] = "01a2df9a-e4c0-7000-8000-0000000000a3", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T07:30:30Z", ["offeredAt"] = "2027-01-04T07:30:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2df9a-e4c0-7000-8000-0000000000f3", ["rideId"] = "01a2df9a-e4c0-7000-8000-0000000000a3", ["acceptedAt"] = "2027-01-04T07:30:10Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2df9a-e4c0-7000-8000-0000000000a3", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T07:30:11Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CustomerPickedUp") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2df9a-e4c0-7000-8000-0000000000a3", ["pickedUpAt"] = "2027-01-04T07:35:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CustomerDroppedOff") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2df9a-e4c0-7000-8000-0000000000a3", ["droppedOffAt"] = "2027-01-04T06:20:00Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("FreeCab", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["zone"] = "Harbour", ["waitingSince"] = "2027-01-04T06:30:00Z" }),
                ],
            })
            .LinksToSpecification("FreeCab/keeps a cab s place when it loses a ride", new SpecificationBody
            {
                Note = "Dispatch asks for a cab in Harbour at 08:00:00. Fleet recorded each event at the time it carries",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["shiftId"] = "01a2df3f-5740-7000-8000-000000000003", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d9", ["driverNumber"] = "9", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:30:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T07:58:30Z", ["offeredAt"] = "2027-01-04T07:58:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["acceptedAt"] = "2027-01-04T07:58:20Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CabReleased") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["reason"] = "Customer cancelled", ["releasedAt"] = "2027-01-04T07:59:00Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("FreeCab", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["zone"] = "Harbour", ["waitingSince"] = "2027-01-04T06:00:00Z" }),
                ],
            })
            .LinksToSpecification("FreeCab/keeps a cab s place after a yes that got to the cab late", new SpecificationBody
            {
                Note = "Dispatch asks for a cab in Harbour at 08:00:00. Fleet recorded each event at the time it carries. The yes got to the cab after the offer's time",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["shiftId"] = "01a2df3f-5740-7000-8000-000000000003", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d9", ["driverNumber"] = "9", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:30:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T07:58:30Z", ["offeredAt"] = "2027-01-04T07:58:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["acceptedAt"] = "2027-01-04T07:58:33Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CabReleased") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["reason"] = "Too late", ["releasedAt"] = "2027-01-04T07:58:37Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("FreeCab", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["zone"] = "Harbour", ["waitingSince"] = "2027-01-04T06:00:00Z" }),
                ],
            })
            .LinksToSpecification("FreeCab/counts from a lapse when it then loses a ride", new SpecificationBody
            {
                Note = "Dispatch asks for a cab in Harbour at 08:00:00. Fleet recorded each event at the time it carries. Nobody answered the first offer",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["shiftId"] = "01a2df3f-5740-7000-8000-000000000003", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d9", ["driverNumber"] = "9", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:30:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2df9a-e4c0-7000-8000-0000000000f3", ["rideId"] = "01a2df9a-e4c0-7000-8000-0000000000a3", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T07:30:30Z", ["offeredAt"] = "2027-01-04T07:30:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T07:58:30Z", ["offeredAt"] = "2027-01-04T07:58:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["acceptedAt"] = "2027-01-04T07:58:20Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CabReleased") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["reason"] = "Customer cancelled", ["releasedAt"] = "2027-01-04T07:59:00Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("FreeCab", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["zone"] = "Harbour", ["waitingSince"] = "2027-01-04T06:30:00Z" }),
                ],
            })
            .LinksToSpecification("FreeCab/keeps a cab s place after a no show in another zone", new SpecificationBody
            {
                Note = "Dispatch asks for a cab in Harbour at 08:00:00. Fleet recorded each event at the time it carries",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Airport", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["shiftId"] = "01a2df3f-5740-7000-8000-000000000003", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d9", ["driverNumber"] = "9", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:30:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T07:30:30Z", ["offeredAt"] = "2027-01-04T07:30:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["acceptedAt"] = "2027-01-04T07:30:10Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ZoneEntered") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["zone"] = "Harbour", ["enteredAt"] = "2027-01-04T07:40:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CabReleased") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["reason"] = "No-show", ["releasedAt"] = "2027-01-04T07:50:00Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("FreeCab", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["zone"] = "Harbour", ["waitingSince"] = "2027-01-04T06:00:00Z" }),
                ],
            })
            .LinksToSpecification("FreeCab/keeps a cab s place after a no to a ride in another zone", new SpecificationBody
            {
                Note = "Dispatch asks for a cab in Harbour at 08:00:00. Fleet recorded each event at the time it carries",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Airport", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["shiftId"] = "01a2df3f-5740-7000-8000-000000000003", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d9", ["driverNumber"] = "9", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:30:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T07:58:30Z", ["offeredAt"] = "2027-01-04T07:58:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ZoneEntered") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["zone"] = "Harbour", ["enteredAt"] = "2027-01-04T07:58:10Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferDeclined") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["declinedAt"] = "2027-01-04T07:58:20Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("FreeCab", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["zone"] = "Harbour", ["waitingSince"] = "2027-01-04T06:00:00Z" }),
                ],
            })
            .LinksToSpecification("FreeCab/keeps a cab s place after a no to a ride in another zone also when it got to the cab late", new SpecificationBody
            {
                Note = "Dispatch asks for a cab in Harbour at 08:00:00. Fleet recorded each event at the time it carries. The no got to the cab after the offer's time",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Airport", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["shiftId"] = "01a2df3f-5740-7000-8000-000000000003", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d9", ["driverNumber"] = "9", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:30:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T07:58:30Z", ["offeredAt"] = "2027-01-04T07:58:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ZoneEntered") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["zone"] = "Harbour", ["enteredAt"] = "2027-01-04T07:58:10Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferDeclined") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["declinedAt"] = "2027-01-04T07:58:33Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("FreeCab", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["zone"] = "Harbour", ["waitingSince"] = "2027-01-04T06:00:00Z" }),
                ],
            })
            .LinksToSpecification("FreeCab/sends a cab that can t come to the back", new SpecificationBody
            {
                Note = "Dispatch asks for a cab in Harbour at 08:00:00. Fleet recorded each event at the time it carries",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["shiftId"] = "01a2df3f-5740-7000-8000-000000000003", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d9", ["driverNumber"] = "9", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:30:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T07:58:30Z", ["offeredAt"] = "2027-01-04T07:58:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["acceptedAt"] = "2027-01-04T07:58:20Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CabReleased") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["reason"] = "Cab can't come", ["releasedAt"] = "2027-01-04T07:59:00Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("FreeCab", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["zone"] = "Harbour", ["waitingSince"] = "2027-01-04T06:30:00Z" }),
                ],
            })
            .LinksToSpecification("FreeCab/finds no cab", new SpecificationBody
            {
                Note = "Dispatch asks for a cab in Harbour at 08:00:00. Fleet recorded each event at the time it carries",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftEnded") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["endedAt"] = "2027-01-04T07:50:00Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("FreeCab", SpecificationReadModelShape.None, SpecificationMatchMode.Exact),
                ],
            })
            .Describe("Dispatch asks for the free cab that has waited longest in the ride's zone, or in any zone if that one is empty. A cab that was asked already comes last, and one whose driver said no is left out.");

        // From chapter 'Put the offer to the cab', actor ''.
        // Dispatch's offer reaches the cab, which holds it until its time is over.
        model.Automation("ReceiveOffer")
            .TriggeredBy("Dispatch, by gRPC", TriggerKind.MessageHandler)
            .Command<ReceiveOffer>()
            .Against<Cab>()
            .Emits<OfferReceived>()
            .OnStream<Cab>()
            .LinksToSpecification("ReceiveOffer/puts the offer to a free cab", new SpecificationBody
            {
                Note = "The clock says 08:00:00",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("ReceiveOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["sentAt"] = "2027-01-04T08:00:00Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("OfferReceived", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }) with { Stream = "Cab" },
                ],
            })
            .LinksToSpecification("ReceiveOffer/takes an offer once the last one is over", new SpecificationBody
            {
                Note = "The clock says 08:00:00",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T07:59:30Z", ["offeredAt"] = "2027-01-04T07:59:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("ReceiveOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["sentAt"] = "2027-01-04T08:00:00Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("OfferReceived", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }) with { Stream = "Cab" },
                ],
            })
            .LinksToSpecification("ReceiveOffer/takes an offer at the second the last one s time is over", new SpecificationBody
            {
                Note = "The clock says 08:00:00",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:00Z", ["offeredAt"] = "2027-01-04T07:59:30Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("ReceiveOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["sentAt"] = "2027-01-04T07:59:59Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("OfferReceived", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }) with { Stream = "Cab" },
                ],
            })
            .LinksToSpecification("ReceiveOffer/takes the next offer right after a no", new SpecificationBody
            {
                Note = "The clock says 08:00:00. The last offer would have held until 08:00:20",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:20Z", ["offeredAt"] = "2027-01-04T07:59:50Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferDeclined") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["declinedAt"] = "2027-01-04T07:59:59Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("ReceiveOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["sentAt"] = "2027-01-04T08:00:00Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("OfferReceived", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }) with { Stream = "Cab" },
                ],
            })
            .LinksToSpecification("ReceiveOffer/puts a second offer of the same ride to the cab", new SpecificationBody
            {
                Note = "The clock says 08:00:36",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("ReceiveOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-e8a0-7000-8000-0000000000f4", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:01:06Z", ["sentAt"] = "2027-01-04T08:00:36Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("OfferReceived", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-e8a0-7000-8000-0000000000f4", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:01:06Z", ["offeredAt"] = "2027-01-04T08:00:36Z" }) with { Stream = "Cab" },
                ],
            })
            .LinksToSpecification("ReceiveOffer/takes an offer on a new shift whatever the last one left open", new SpecificationBody
            {
                Note = "The clock says 08:00:00",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:20Z", ["offeredAt"] = "2027-01-04T07:59:50Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftEnded") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["endedAt"] = "2027-01-04T07:59:55Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2e46e-db00-7000-8000-000000000002", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T07:59:58Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("ReceiveOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["sentAt"] = "2027-01-04T08:00:00Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("OfferReceived", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }) with { Stream = "Cab" },
                ],
            })
            .LinksToSpecification("ReceiveOffer/refuses a cab that is not on shift", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftEnded") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["endedAt"] = "2027-01-04T07:50:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("ReceiveOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["sentAt"] = "2027-01-04T08:00:00Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("Cab 12 is not on shift"),
                ],
            })
            .LinksToSpecification("ReceiveOffer/refuses a cab that has a ride", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T07:59:30Z", ["offeredAt"] = "2027-01-04T07:59:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["acceptedAt"] = "2027-01-04T07:59:10Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("ReceiveOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["sentAt"] = "2027-01-04T08:00:00Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("Cab 12 has a ride"),
                ],
            })
            .LinksToSpecification("ReceiveOffer/refuses a cab that has another offer", new SpecificationBody
            {
                Note = "The clock says 08:00:00",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:20Z", ["offeredAt"] = "2027-01-04T07:59:50Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("ReceiveOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["sentAt"] = "2027-01-04T08:00:00Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("Cab 12 has another offer"),
                ],
            })
            .LinksToSpecification("ReceiveOffer/refuses a cab fleet does not know", new SpecificationBody
            {
                Act = SpecificationActDescriptor.MessageReceived("ReceiveOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c99", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["sentAt"] = "2027-01-04T08:00:00Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("There is no such cab"),
                ],
            })
            .LinksToSpecification("ReceiveOffer/ignores an offer whose time is over", new SpecificationBody
            {
                Note = "The clock says 08:01:00. The cab handles it and records nothing, and it is no refusal",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("ReceiveOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["sentAt"] = "2027-01-04T08:00:00Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("ReceiveOffer/ignores an offer at the second its time is over", new SpecificationBody
            {
                Note = "The clock says 08:00:30. The cab handles it and records nothing, and it is no refusal",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("ReceiveOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["sentAt"] = "2027-01-04T08:00:00Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("ReceiveOffer/ignores an offer that got past the check", new SpecificationBody
            {
                Note = "The clock says 08:00:00. The message reaches the cab itself. The cab handles it and records nothing, and it is no refusal. Dispatch is told, and looks for the next cab at once",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:29Z", ["offeredAt"] = "2027-01-04T07:59:59Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("ReceiveOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["sentAt"] = "2027-01-04T08:00:00Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("ReceiveOffer/says no to an offer that gets to the cab just after its shift", new SpecificationBody
            {
                Note = "The clock says 08:00:00. The message reaches the cab itself. The cab handles it and records nothing, and it is no refusal. Dispatch is told, and looks for the next cab at once",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftEnded") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["endedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("ReceiveOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["sentAt"] = "2027-01-04T08:00:00Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("ReceiveOffer/does nothing the second time", new SpecificationBody
            {
                Note = "The clock says 08:00:05. The cab handles it and records nothing, and it is no refusal",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("ReceiveOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["sentAt"] = "2027-01-04T08:00:00Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("ReceiveOffer/does nothing when it comes again after the yes", new SpecificationBody
            {
                Note = "The clock says 08:00:15. The cab handles it and records nothing, and it is no refusal",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("ReceiveOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["sentAt"] = "2027-01-04T08:00:00Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .Describe("Dispatch's offer reaches the cab, which holds it until its time is over.");

        // From chapter 'See the terminal', actor ''.
        // The driver sees what the cab is asked to do now. The terminal holds a stream open, and gets the screen at once, and again whenever it changes.
        model.View<TerminalScreen>()
            .On<ShiftStarted>()
            .On<OfferReceived>()
            .On<OfferAccepted>()
            .On<OfferDeclined>()
            .On<RideConfirmed>()
            .On<CabReleased>()
            .On<CustomerPickedUp>()
            .On<CustomerDroppedOff>()
            .On<ShiftEnded>()
            .LinksToSpecification("TerminalScreen/shows a cab as free once its shift has started", new SpecificationBody
            {
                Note = "The clock says 06:00:00",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("TerminalScreen", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["status"] = "Free" }),
                ],
            })
            .LinksToSpecification("TerminalScreen/shows an offer by its zone", new SpecificationBody
            {
                Note = "The clock says 08:00:05. There is no address yet",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("TerminalScreen", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["status"] = "Offer", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z" }),
                ],
            })
            .LinksToSpecification("TerminalScreen/shows the ride s zone wherever the cab is", new SpecificationBody
            {
                Note = "The clock says 08:00:05. The cab drove to Station before the offer, and to Old Town after it",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ZoneEntered") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["zone"] = "Station", ["enteredAt"] = "2027-01-04T07:40:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ZoneEntered") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["zone"] = "Old Town", ["enteredAt"] = "2027-01-04T08:00:03Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("TerminalScreen", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["status"] = "Offer", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z" }),
                ],
            })
            .LinksToSpecification("TerminalScreen/shows an offer no more once its time is over", new SpecificationBody
            {
                Note = "The clock says 08:00:31",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("TerminalScreen", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["status"] = "Free" }),
                ],
            })
            .LinksToSpecification("TerminalScreen/shows an offer no more at the second its time is over", new SpecificationBody
            {
                Note = "The clock says 08:00:30",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("TerminalScreen", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["status"] = "Free" }),
                ],
            })
            .LinksToSpecification("TerminalScreen/shows an offer no more after a no", new SpecificationBody
            {
                Note = "The clock says 08:00:10",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferDeclined") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["declinedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("TerminalScreen", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["status"] = "Free" }),
                ],
            })
            .LinksToSpecification("TerminalScreen/asks the driver to wait after a yes", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("TerminalScreen", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["status"] = "Waiting", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour" }),
                ],
            })
            .LinksToSpecification("TerminalScreen/shows the address once the ride is confirmed", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("TerminalScreen", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["status"] = "On the way", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street" }),
                ],
            })
            .LinksToSpecification("TerminalScreen/says why a ride is gone", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CabReleased") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["releasedAt"] = "2027-01-04T08:04:00Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("TerminalScreen", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["status"] = "Free", ["notice"] = "Customer cancelled" }),
                ],
            })
            .LinksToSpecification("TerminalScreen/says why an offer was taken back", new SpecificationBody
            {
                Note = "The clock says 08:00:10. The driver had not answered yet",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CabReleased") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["releasedAt"] = "2027-01-04T08:00:09Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("TerminalScreen", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["status"] = "Free", ["notice"] = "Customer cancelled" }),
                ],
            })
            .LinksToSpecification("TerminalScreen/goes on saying why in another zone", new SpecificationBody
            {
                Note = "The clock says 08:06:00",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CabReleased") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["releasedAt"] = "2027-01-04T08:04:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ZoneEntered") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["zone"] = "Station", ["enteredAt"] = "2027-01-04T08:06:00Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("TerminalScreen", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["status"] = "Free", ["notice"] = "Customer cancelled" }),
                ],
            })
            .LinksToSpecification("TerminalScreen/shows the next offer with nothing of the last ride", new SpecificationBody
            {
                Note = "The clock says 08:05:05. The address and the notice were of the last ride",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CabReleased") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["releasedAt"] = "2027-01-04T08:04:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["zone"] = "Station", ["holdsUntil"] = "2027-01-04T08:05:30Z", ["offeredAt"] = "2027-01-04T08:05:00Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("TerminalScreen", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["status"] = "Offer", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["zone"] = "Station", ["holdsUntil"] = "2027-01-04T08:05:30Z" }),
                ],
            })
            .LinksToSpecification("TerminalScreen/shows a customer on board", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CustomerPickedUp") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["pickedUpAt"] = "2027-01-04T08:10:00Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("TerminalScreen", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["status"] = "On board", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street" }),
                ],
            })
            .LinksToSpecification("TerminalScreen/shows the cab as free after the drop off", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CustomerPickedUp") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["pickedUpAt"] = "2027-01-04T08:10:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CustomerDroppedOff") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["droppedOffAt"] = "2027-01-04T08:25:00Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("TerminalScreen", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["status"] = "Free" }),
                ],
            })
            .LinksToSpecification("TerminalScreen/shows a cab that is off shift", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftEnded") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["endedAt"] = "2027-01-04T07:50:00Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("TerminalScreen", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["status"] = "Off shift" }),
                ],
            })
            .LinksToSpecification("TerminalScreen/shows a cab that had no shift yet as off shift", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("TerminalScreen", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["status"] = "Off shift" }),
                ],
            })
            .LinksToSpecification("TerminalScreen/sends the screen at once when a terminal starts to watch", new SpecificationBody
            {
                Note = "The clock says 08:00:05. The offer was there before the terminal began to watch, as when it calls again",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("TerminalScreen", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["status"] = "Offer", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z" }),
                ],
            })
            .LinksToSpecification("TerminalScreen/sends an offer as soon as the cab has it", new SpecificationBody
            {
                Note = "The clock says 08:00:00. The terminal has watched since before the offer, and does nothing to get it",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("TerminalScreen", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["status"] = "Offer", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z" }),
                ],
            })
            .LinksToSpecification("TerminalScreen/sends the cab as free at the second its offer is over", new SpecificationBody
            {
                Note = "The clock says 08:00:30. The terminal has watched since 08:00:29, and nothing is recorded in between",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("TerminalScreen", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["status"] = "Free" }),
                ],
            })
            .LinksToSpecification("TerminalScreen/sends the end of the shift", new SpecificationBody
            {
                Note = "The clock says 07:50:00. The terminal has watched since before the end",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftEnded") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["endedAt"] = "2027-01-04T07:50:00Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("TerminalScreen", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["status"] = "Off shift" }),
                ],
            })
            .Describe("The driver sees what the cab is asked to do now. The terminal holds a stream open, and gets the screen at once, and again whenever it changes.");

        // From chapter 'Accept an offer', actor ''.
        // The driver says yes. The cab is taken from here on, and the ride is its own once Dispatch confirms it.
        model.Command<AcceptOffer>()
            .Emits<OfferAccepted>()
            .OnStream<Cab>()
            .LinksToSpecification("AcceptOffer/accepts the offer", new SpecificationBody
            {
                Note = "The clock says 08:00:10. Dispatch is told",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/offers/{offerId}/accept", "AcceptOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["sentAt"] = "2027-01-04T08:00:10Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("OfferAccepted", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }) with { Stream = "Cab" },
                ],
            })
            .LinksToSpecification("AcceptOffer/takes a yes that gets to the cab after the offer s time", new SpecificationBody
            {
                Note = "The clock says 08:00:33. Fleet took the call in time, and the message reaches the cab itself. Dispatch is told",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("AcceptOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["sentAt"] = "2027-01-04T08:00:28Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("OfferAccepted", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:33Z" }) with { Stream = "Cab" },
                ],
            })
            .LinksToSpecification("AcceptOffer/refuses once the time is over", new SpecificationBody
            {
                Note = "The clock says 08:00:31. The sent time does not count",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/offers/{offerId}/accept", "AcceptOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["sentAt"] = "2027-01-04T08:00:10Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("This offer is not open to cab 12"),
                ],
            })
            .LinksToSpecification("AcceptOffer/refuses a yes at the second the time is over", new SpecificationBody
            {
                Note = "The clock says 08:00:30. The sent time does not count",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/offers/{offerId}/accept", "AcceptOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["sentAt"] = "2027-01-04T08:00:10Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("This offer is not open to cab 12"),
                ],
            })
            .LinksToSpecification("AcceptOffer/refuses an offer the cab does not have", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/offers/{offerId}/accept", "AcceptOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["sentAt"] = "2027-01-04T08:00:10Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("This offer is not open to cab 12"),
                ],
            })
            .LinksToSpecification("AcceptOffer/refuses an offer the driver declined", new SpecificationBody
            {
                Note = "The clock says 08:00:10",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferDeclined") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["declinedAt"] = "2027-01-04T08:00:05Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/offers/{offerId}/accept", "AcceptOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["sentAt"] = "2027-01-04T08:00:10Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("This offer is not open to cab 12"),
                ],
            })
            .LinksToSpecification("AcceptOffer/refuses a yes after the end of the shift", new SpecificationBody
            {
                Note = "The clock says 08:00:10",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftEnded") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["endedAt"] = "2027-01-04T08:00:05Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/offers/{offerId}/accept", "AcceptOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["sentAt"] = "2027-01-04T08:00:10Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("This offer is not open to cab 12"),
                ],
            })
            .LinksToSpecification("AcceptOffer/refuses a yes to an earlier offer of the same ride", new SpecificationBody
            {
                Note = "The clock says 08:00:40",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-e8a0-7000-8000-0000000000f4", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:01:06Z", ["offeredAt"] = "2027-01-04T08:00:36Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/offers/{offerId}/accept", "AcceptOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["sentAt"] = "2027-01-04T08:00:10Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("This offer is not open to cab 12"),
                ],
            })
            .LinksToSpecification("AcceptOffer/refuses a cab fleet does not know", new SpecificationBody
            {
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/offers/{offerId}/accept", "AcceptOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c99", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["sentAt"] = "2027-01-04T08:00:10Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c99", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("There is no such cab"),
                ],
            })
            .LinksToSpecification("AcceptOffer/ignores a yes that got past the check", new SpecificationBody
            {
                Note = "The clock says 08:00:10. The message reaches the cab itself. The cab handles it and records nothing, and it is no refusal",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CabReleased") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["releasedAt"] = "2027-01-04T08:00:09Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("AcceptOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["sentAt"] = "2027-01-04T08:00:10Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("AcceptOffer/does nothing the second time", new SpecificationBody
            {
                Note = "The cab handles it and records nothing, and it is no refusal",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/offers/{offerId}/accept", "AcceptOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["sentAt"] = "2027-01-04T08:00:10Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .Describe("The driver says yes. The cab is taken from here on, and the ride is its own once Dispatch confirms it.");

        // From chapter 'Confirm the ride to the cab', actor ''.
        // The cab learns that the ride is its own, and where to go.
        model.Automation("ConfirmRide")
            .TriggeredBy("Dispatch, by gRPC", TriggerKind.MessageHandler)
            .Command<ConfirmRide>()
            .Against<Cab>()
            .Emits<RideConfirmed>()
            .OnStream<Cab>()
            .LinksToSpecification("ConfirmRide/gives the cab the address", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("ConfirmRide", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["sentAt"] = "2027-01-04T08:00:11Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("RideConfirmed", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }) with { Stream = "Cab" },
                ],
            })
            .LinksToSpecification("ConfirmRide/ignores a confirmation that comes after the release", new SpecificationBody
            {
                Note = "The cab handles it and records nothing, and it is no refusal",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CabReleased") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["releasedAt"] = "2027-01-04T08:00:20Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("ConfirmRide", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["sentAt"] = "2027-01-04T08:00:11Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("ConfirmRide/does nothing the second time", new SpecificationBody
            {
                Note = "The cab handles it and records nothing, and it is no refusal",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("ConfirmRide", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["sentAt"] = "2027-01-04T08:00:11Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("ConfirmRide/refuses a cab fleet does not know", new SpecificationBody
            {
                Act = SpecificationActDescriptor.MessageReceived("ConfirmRide", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c99", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["sentAt"] = "2027-01-04T08:00:11Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("There is no such cab"),
                ],
            })
            .Describe("The cab learns that the ride is its own, and where to go.");

        // From chapter 'Decline an offer', actor ''.
        // The driver says no.
        model.Command<DeclineOffer>()
            .Emits<OfferDeclined>()
            .OnStream<Cab>()
            .LinksToSpecification("DeclineOffer/declines the offer", new SpecificationBody
            {
                Note = "The clock says 08:00:10. Dispatch is told",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/offers/{offerId}/decline", "DeclineOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["sentAt"] = "2027-01-04T08:00:10Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("OfferDeclined", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["declinedAt"] = "2027-01-04T08:00:10Z" }) with { Stream = "Cab" },
                ],
            })
            .LinksToSpecification("DeclineOffer/takes a no that gets to the cab after the offer s time", new SpecificationBody
            {
                Note = "The clock says 08:00:33. The message reaches the cab itself. Dispatch is told",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("DeclineOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["sentAt"] = "2027-01-04T08:00:28Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("OfferDeclined", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["declinedAt"] = "2027-01-04T08:00:33Z" }) with { Stream = "Cab" },
                ],
            })
            .LinksToSpecification("DeclineOffer/refuses once the time is over", new SpecificationBody
            {
                Note = "The clock says 08:00:31",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/offers/{offerId}/decline", "DeclineOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["sentAt"] = "2027-01-04T08:00:10Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("This offer is not open to cab 12"),
                ],
            })
            .LinksToSpecification("DeclineOffer/refuses a no at the second the time is over", new SpecificationBody
            {
                Note = "The clock says 08:00:30",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/offers/{offerId}/decline", "DeclineOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["sentAt"] = "2027-01-04T08:00:10Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("This offer is not open to cab 12"),
                ],
            })
            .LinksToSpecification("DeclineOffer/refuses an offer the driver accepted", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/offers/{offerId}/decline", "DeclineOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["sentAt"] = "2027-01-04T08:00:10Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("Cab 12 has accepted this ride"),
                ],
            })
            .LinksToSpecification("DeclineOffer/refuses an offer the cab does not have", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/offers/{offerId}/decline", "DeclineOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["sentAt"] = "2027-01-04T08:00:10Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("This offer is not open to cab 12"),
                ],
            })
            .LinksToSpecification("DeclineOffer/refuses a no to an earlier offer of the same ride", new SpecificationBody
            {
                Note = "The clock says 08:00:40",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-e8a0-7000-8000-0000000000f4", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:01:06Z", ["offeredAt"] = "2027-01-04T08:00:36Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/offers/{offerId}/decline", "DeclineOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["sentAt"] = "2027-01-04T08:00:10Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("This offer is not open to cab 12"),
                ],
            })
            .LinksToSpecification("DeclineOffer/refuses a cab fleet does not know", new SpecificationBody
            {
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/offers/{offerId}/decline", "DeclineOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c99", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["sentAt"] = "2027-01-04T08:00:10Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c99", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("There is no such cab"),
                ],
            })
            .LinksToSpecification("DeclineOffer/leaves the next offer alone", new SpecificationBody
            {
                Note = "The clock says 08:00:12. The cab handles it and records nothing, and it is no refusal",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferDeclined") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["declinedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:41Z", ["offeredAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/offers/{offerId}/decline", "DeclineOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["sentAt"] = "2027-01-04T08:00:10Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("DeclineOffer/ignores a no that got past the check", new SpecificationBody
            {
                Note = "The message reaches the cab itself. The cab handles it and records nothing, and it is no refusal",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("DeclineOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["sentAt"] = "2027-01-04T08:00:10Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("DeclineOffer/does nothing the second time", new SpecificationBody
            {
                Note = "The clock says 08:00:31. The cab handles it and records nothing, and it is no refusal",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferDeclined") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["declinedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/offers/{offerId}/decline", "DeclineOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["sentAt"] = "2027-01-04T08:00:10Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("DeclineOffer/does nothing when it comes again after the shift s end", new SpecificationBody
            {
                Note = "The clock says 08:00:14. The cab handles it and records nothing, and it is no refusal",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferDeclined") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["declinedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftEnded") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["endedAt"] = "2027-01-04T08:00:12Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/offers/{offerId}/decline", "DeclineOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["sentAt"] = "2027-01-04T08:00:10Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .Describe("The driver says no.");

        // From chapter 'Pick the customer up', actor ''.
        // The customer gets in.
        model.Command<PickUpCustomer>()
            .Emits<CustomerPickedUp>()
            .OnStream<Cab>()
            .LinksToSpecification("PickUpCustomer/picks the customer up", new SpecificationBody
            {
                Note = "The clock says 08:10:02. Dispatch is told",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/rides/{rideId}/pick-up", "PickUpCustomer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["sentAt"] = "2027-01-04T08:10:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("CustomerPickedUp", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["pickedUpAt"] = "2027-01-04T08:10:00Z" }) with { Stream = "Cab" },
                ],
            })
            .LinksToSpecification("PickUpCustomer/lets the office record a pick up", new SpecificationBody
            {
                Note = "The office takes the ride id from the board of cabs on shift. Dispatch is told",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/rides/{rideId}/pick-up", "PickUpCustomer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["sentAt"] = "2027-01-04T08:10:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("CustomerPickedUp", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["pickedUpAt"] = "2027-01-04T08:10:00Z" }) with { Stream = "Cab" },
                ],
            })
            .LinksToSpecification("PickUpCustomer/takes a pick up whose time is too far ahead", new SpecificationBody
            {
                Note = "The clock says 08:10:00. Dispatch is told",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/rides/{rideId}/pick-up", "PickUpCustomer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["sentAt"] = "2027-01-04T15:10:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("CustomerPickedUp", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["pickedUpAt"] = "2027-01-04T15:10:00Z" }) with { Stream = "Cab" },
                ],
            })
            .LinksToSpecification("PickUpCustomer/refuses before dispatch has confirmed", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/rides/{rideId}/pick-up", "PickUpCustomer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["sentAt"] = "2027-01-04T08:10:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("Dispatch has not confirmed this ride"),
                ],
            })
            .LinksToSpecification("PickUpCustomer/refuses a ride the cab lost", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CabReleased") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["releasedAt"] = "2027-01-04T08:04:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/rides/{rideId}/pick-up", "PickUpCustomer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["sentAt"] = "2027-01-04T08:10:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("Cab 12 does not have this ride"),
                ],
            })
            .LinksToSpecification("PickUpCustomer/refuses the last ride once the cab has the next", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CabReleased") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["releasedAt"] = "2027-01-04T08:04:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["zone"] = "Station", ["holdsUntil"] = "2027-01-04T08:05:30Z", ["offeredAt"] = "2027-01-04T08:05:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["acceptedAt"] = "2027-01-04T08:05:10Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["address"] = "2 Station Road", ["confirmedAt"] = "2027-01-04T08:05:11Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/rides/{rideId}/pick-up", "PickUpCustomer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["sentAt"] = "2027-01-04T08:10:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("Cab 12 does not have this ride"),
                ],
            })
            .LinksToSpecification("PickUpCustomer/refuses a ride the cab never had", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/rides/{rideId}/pick-up", "PickUpCustomer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["sentAt"] = "2027-01-04T08:10:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("Cab 12 does not have this ride"),
                ],
            })
            .LinksToSpecification("PickUpCustomer/refuses a cab fleet does not know", new SpecificationBody
            {
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/rides/{rideId}/pick-up", "PickUpCustomer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c99", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["sentAt"] = "2027-01-04T08:10:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c99", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("There is no such cab"),
                ],
            })
            .LinksToSpecification("PickUpCustomer/ignores a pick up that got past the check", new SpecificationBody
            {
                Note = "The message reaches the cab itself. The cab handles it and records nothing, and it is no refusal",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CabReleased") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["releasedAt"] = "2027-01-04T08:10:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("PickUpCustomer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["sentAt"] = "2027-01-04T08:10:00Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("PickUpCustomer/leaves the next ride alone", new SpecificationBody
            {
                Note = "The message reaches the cab itself. The cab handles it and records nothing, and it is no refusal",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CabReleased") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["releasedAt"] = "2027-01-04T08:04:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["zone"] = "Station", ["holdsUntil"] = "2027-01-04T08:05:30Z", ["offeredAt"] = "2027-01-04T08:05:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["acceptedAt"] = "2027-01-04T08:05:10Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["address"] = "2 Station Road", ["confirmedAt"] = "2027-01-04T08:05:11Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("PickUpCustomer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["sentAt"] = "2027-01-04T08:10:00Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("PickUpCustomer/does nothing the second time", new SpecificationBody
            {
                Note = "The cab handles it and records nothing, and it is no refusal",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CustomerPickedUp") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["pickedUpAt"] = "2027-01-04T08:10:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/rides/{rideId}/pick-up", "PickUpCustomer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["sentAt"] = "2027-01-04T08:10:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("PickUpCustomer/does nothing when it comes again after the drop off", new SpecificationBody
            {
                Note = "The cab handles it and records nothing, and it is no refusal",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CustomerPickedUp") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["pickedUpAt"] = "2027-01-04T08:10:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CustomerDroppedOff") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["droppedOffAt"] = "2027-01-04T08:25:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/rides/{rideId}/pick-up", "PickUpCustomer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["sentAt"] = "2027-01-04T08:10:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("PickUpCustomer/does nothing when it comes again after the shift s end", new SpecificationBody
            {
                Note = "The clock says 14:05:00. The cab handles it and records nothing, and it is no refusal",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CustomerPickedUp") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["pickedUpAt"] = "2027-01-04T08:10:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CustomerDroppedOff") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["droppedOffAt"] = "2027-01-04T08:25:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftEnded") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["endedAt"] = "2027-01-04T14:00:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/rides/{rideId}/pick-up", "PickUpCustomer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["sentAt"] = "2027-01-04T08:10:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .Describe("The customer gets in.");

        // From chapter 'Drop the customer off', actor ''.
        // The customer gets out, and the cab is free again.
        model.Command<DropOffCustomer>()
            .Emits<CustomerDroppedOff>()
            .OnStream<Cab>()
            .LinksToSpecification("DropOffCustomer/drops the customer off", new SpecificationBody
            {
                Note = "The clock says 08:25:02. Dispatch is told",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CustomerPickedUp") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["pickedUpAt"] = "2027-01-04T08:10:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/rides/{rideId}/drop-off", "DropOffCustomer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["sentAt"] = "2027-01-04T08:25:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("CustomerDroppedOff", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["droppedOffAt"] = "2027-01-04T08:25:00Z" }) with { Stream = "Cab" },
                ],
            })
            .LinksToSpecification("DropOffCustomer/lets the office record a drop off", new SpecificationBody
            {
                Note = "The office takes the ride id from the board of cabs on shift. Dispatch is told",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CustomerPickedUp") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["pickedUpAt"] = "2027-01-04T08:10:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/rides/{rideId}/drop-off", "DropOffCustomer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["sentAt"] = "2027-01-04T08:25:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("CustomerDroppedOff", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["droppedOffAt"] = "2027-01-04T08:25:00Z" }) with { Stream = "Cab" },
                ],
            })
            .LinksToSpecification("DropOffCustomer/takes a drop off whose time is before the pick up", new SpecificationBody
            {
                Note = "The clock says 08:25:00. Dispatch is told",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CustomerPickedUp") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["pickedUpAt"] = "2027-01-04T08:10:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/rides/{rideId}/drop-off", "DropOffCustomer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["sentAt"] = "2027-01-04T07:25:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("CustomerDroppedOff", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["droppedOffAt"] = "2027-01-04T07:25:00Z" }) with { Stream = "Cab" },
                ],
            })
            .LinksToSpecification("DropOffCustomer/takes a drop off whose time is too far ahead", new SpecificationBody
            {
                Note = "The clock says 08:25:00. Dispatch is told",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CustomerPickedUp") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["pickedUpAt"] = "2027-01-04T08:10:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/rides/{rideId}/drop-off", "DropOffCustomer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["sentAt"] = "2027-01-04T15:25:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("CustomerDroppedOff", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["droppedOffAt"] = "2027-01-04T15:25:00Z" }) with { Stream = "Cab" },
                ],
            })
            .LinksToSpecification("DropOffCustomer/refuses before the pick up", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/rides/{rideId}/drop-off", "DropOffCustomer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["sentAt"] = "2027-01-04T08:25:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("The customer is not on board"),
                ],
            })
            .LinksToSpecification("DropOffCustomer/refuses a ride the cab never had", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/rides/{rideId}/drop-off", "DropOffCustomer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["sentAt"] = "2027-01-04T08:25:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("Cab 12 does not have this ride"),
                ],
            })
            .LinksToSpecification("DropOffCustomer/refuses a cab fleet does not know", new SpecificationBody
            {
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/rides/{rideId}/drop-off", "DropOffCustomer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c99", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["sentAt"] = "2027-01-04T08:25:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c99", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("There is no such cab"),
                ],
            })
            .LinksToSpecification("DropOffCustomer/leaves the next ride alone", new SpecificationBody
            {
                Note = "The cab handles it and records nothing, and it is no refusal",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CustomerPickedUp") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["pickedUpAt"] = "2027-01-04T08:10:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CustomerDroppedOff") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["droppedOffAt"] = "2027-01-04T08:25:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["zone"] = "Station", ["holdsUntil"] = "2027-01-04T08:26:30Z", ["offeredAt"] = "2027-01-04T08:26:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["acceptedAt"] = "2027-01-04T08:26:10Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["address"] = "2 Station Road", ["confirmedAt"] = "2027-01-04T08:26:11Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CustomerPickedUp") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["pickedUpAt"] = "2027-01-04T08:30:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/rides/{rideId}/drop-off", "DropOffCustomer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["sentAt"] = "2027-01-04T08:25:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("DropOffCustomer/does nothing the second time", new SpecificationBody
            {
                Note = "The cab handles it and records nothing, and it is no refusal",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CustomerPickedUp") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["pickedUpAt"] = "2027-01-04T08:10:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CustomerDroppedOff") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["droppedOffAt"] = "2027-01-04T08:25:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/rides/{rideId}/drop-off", "DropOffCustomer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["sentAt"] = "2027-01-04T08:25:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("DropOffCustomer/does nothing when it comes again after the shift s end", new SpecificationBody
            {
                Note = "The clock says 14:05:00. The cab handles it and records nothing, and it is no refusal",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CustomerPickedUp") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["pickedUpAt"] = "2027-01-04T08:10:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CustomerDroppedOff") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["droppedOffAt"] = "2027-01-04T08:25:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftEnded") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["endedAt"] = "2027-01-04T14:00:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/rides/{rideId}/drop-off", "DropOffCustomer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["sentAt"] = "2027-01-04T08:25:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .Describe("The customer gets out, and the cab is free again.");

        // From chapter 'Release a cab', actor ''.
        // The ride is not this cab's, or no longer: its yes came too late, or the ride was cancelled. The cab keeps its place in the zone, unless it can't come.
        model.Automation("ReleaseCab")
            .TriggeredBy("Dispatch, by gRPC", TriggerKind.MessageHandler)
            .Command<ReleaseCab>()
            .Against<Cab>()
            .Emits<CabReleased>()
            .OnStream<Cab>()
            .LinksToSpecification("ReleaseCab/releases a cab whose yes came too late", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("ReleaseCab", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Too late", ["sentAt"] = "2027-01-04T08:00:32Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("CabReleased", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Too late", ["releasedAt"] = "2027-01-04T08:00:32Z" }) with { Stream = "Cab" },
                ],
            })
            .LinksToSpecification("ReleaseCab/releases a cab that is on its way", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("ReleaseCab", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["sentAt"] = "2027-01-04T08:04:00Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("CabReleased", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["releasedAt"] = "2027-01-04T08:04:00Z" }) with { Stream = "Cab" },
                ],
            })
            .LinksToSpecification("ReleaseCab/takes an open offer back", new SpecificationBody
            {
                Note = "The clock says 08:00:20",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("ReleaseCab", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["sentAt"] = "2027-01-04T08:00:20Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("CabReleased", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["releasedAt"] = "2027-01-04T08:00:20Z" }) with { Stream = "Cab" },
                ],
            })
            .LinksToSpecification("ReleaseCab/ignores a release once the customer is on board", new SpecificationBody
            {
                Note = "The cab handles it and records nothing, and it is no refusal. The ride goes on",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CustomerPickedUp") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["pickedUpAt"] = "2027-01-04T08:10:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("ReleaseCab", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["sentAt"] = "2027-01-04T08:04:00Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("ReleaseCab/leaves a second offer of the same ride alone", new SpecificationBody
            {
                Note = "The clock says 08:00:40. The cab handles it and records nothing, and it is no refusal. The second offer stays open",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-e8a0-7000-8000-0000000000f4", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:01:06Z", ["offeredAt"] = "2027-01-04T08:00:36Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("ReleaseCab", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Too late", ["sentAt"] = "2027-01-04T08:00:37Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("ReleaseCab/leaves the next ride alone", new SpecificationBody
            {
                Note = "The cab handles it and records nothing, and it is no refusal. The cab keeps ride 2",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CabReleased") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["releasedAt"] = "2027-01-04T08:04:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:05:30Z", ["offeredAt"] = "2027-01-04T08:05:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["acceptedAt"] = "2027-01-04T08:05:10Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("ReleaseCab", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["sentAt"] = "2027-01-04T08:04:00Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("ReleaseCab/does nothing the second time", new SpecificationBody
            {
                Note = "The cab handles it and records nothing, and it is no refusal",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CabReleased") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["releasedAt"] = "2027-01-04T08:04:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("ReleaseCab", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["sentAt"] = "2027-01-04T08:04:00Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("ReleaseCab/refuses a cab fleet does not know", new SpecificationBody
            {
                Act = SpecificationActDescriptor.MessageReceived("ReleaseCab", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c99", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["sentAt"] = "2027-01-04T08:04:00Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("There is no such cab"),
                ],
            })
            .Describe("The ride is not this cab's, or no longer: its yes came too late, or the ride was cancelled. The cab keeps its place in the zone, unless it can't come.");

        model.Shape<ReceiveOffer>()
            .Field("CabId").OfType<Guid>().Identity()
            .Field("OfferId").OfType<Guid>()
            .Field("RideId").OfType<Guid>()
            .Field("Zone").OfType<string>()
            .Field("HoldsUntil").OfType<DateTimeOffset>()
            .Field("SentAt").OfType<DateTimeOffset>();

        model.Shape<AcceptOffer>()
            .Field("CabId").OfType<Guid>().Identity()
            .Field("OfferId").OfType<Guid>()
            .Field("SentAt").OfType<DateTimeOffset>();

        model.Shape<ConfirmRide>()
            .Field("CabId").OfType<Guid>().Identity()
            .Field("OfferId").OfType<Guid>()
            .Field("RideId").OfType<Guid>()
            .Field("Address").OfType<string>()
            .Field("SentAt").OfType<DateTimeOffset>();

        model.Shape<DeclineOffer>()
            .Field("CabId").OfType<Guid>().Identity()
            .Field("OfferId").OfType<Guid>()
            .Field("SentAt").OfType<DateTimeOffset>();

        model.Shape<PickUpCustomer>()
            .Field("CabId").OfType<Guid>().Identity()
            .Field("RideId").OfType<Guid>()
            .Field("SentAt").OfType<DateTimeOffset>();

        model.Shape<DropOffCustomer>()
            .Field("CabId").OfType<Guid>().Identity()
            .Field("RideId").OfType<Guid>()
            .Field("SentAt").OfType<DateTimeOffset>();

        model.Shape<ReleaseCab>()
            .Field("CabId").OfType<Guid>().Identity()
            .Field("OfferId").OfType<Guid>()
            .Field("RideId").OfType<Guid>()
            .Field("Reason").OfType<string>()
            .Field("SentAt").OfType<DateTimeOffset>();

        model.Shape<OfferReceived>()
            .Field("CabId").OfType<Guid>().Identity()
            .Field("OfferId").OfType<Guid>()
            .Field("RideId").OfType<Guid>()
            .Field("Zone").OfType<string>()
            .Field("HoldsUntil").OfType<DateTimeOffset>()
            .Field("OfferedAt").OfType<DateTimeOffset>();

        model.Shape<OfferAccepted>()
            .Field("CabId").OfType<Guid>().Identity()
            .Field("OfferId").OfType<Guid>()
            .Field("RideId").OfType<Guid>()
            .Field("AcceptedAt").OfType<DateTimeOffset>();

        model.Shape<RideConfirmed>()
            .Field("CabId").OfType<Guid>().Identity()
            .Field("RideId").OfType<Guid>()
            .Field("Address").OfType<string>()
            .Field("ConfirmedAt").OfType<DateTimeOffset>();

        model.Shape<OfferDeclined>()
            .Field("CabId").OfType<Guid>().Identity()
            .Field("OfferId").OfType<Guid>()
            .Field("RideId").OfType<Guid>()
            .Field("DeclinedAt").OfType<DateTimeOffset>();

        model.Shape<CustomerPickedUp>()
            .Field("CabId").OfType<Guid>().Identity()
            .Field("RideId").OfType<Guid>()
            .Field("PickedUpAt").OfType<DateTimeOffset>();

        model.Shape<CustomerDroppedOff>()
            .Field("CabId").OfType<Guid>().Identity()
            .Field("RideId").OfType<Guid>()
            .Field("DroppedOffAt").OfType<DateTimeOffset>();

        model.Shape<CabReleased>()
            .Field("CabId").OfType<Guid>().Identity()
            .Field("RideId").OfType<Guid>()
            .Field("Reason").OfType<string>()
            .Field("ReleasedAt").OfType<DateTimeOffset>();

        model.Shape<FreeCab>()
            .Field("CabId").OfType<Guid>().Identity()
            .Field("CabNumber").OfType<int>()
            .Field("Zone").OfType<string>()
            .Field("WaitingSince").OfType<DateTimeOffset>();

        model.Shape<TerminalScreen>()
            .Field("CabId").OfType<Guid>().Identity()
            .Field("Status").OfType<string>()
            .Field("OfferId").OfType<Guid>().Optional()
            .Field("RideId").OfType<Guid>().Optional()
            .Field("Zone").OfType<string>().Optional()
            .Field("Address").OfType<string>().Optional()
            .Field("HoldsUntil").OfType<DateTimeOffset>().Optional()
            .Field("Notice").OfType<string>().Optional();
    }
}
