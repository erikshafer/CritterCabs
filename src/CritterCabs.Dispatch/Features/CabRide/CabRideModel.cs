// Imported from an eventmodelers.ai board by `critterstack import-event-model`.
//
// This is ordinary C# and nothing regenerates it. The segmentation an import performs is a
// set of reported guesses, so a wrong guess is a one-line edit here rather than a re-import.

using System;
using System.Collections.Generic;
using JasperFx.Events.EventModeling;
using CritterCabs.Dispatch;

namespace CritterCabs.Dispatch.CabRide;

public class CabRideModel : EventModelDefinition
{
    public override void Configure(EventModelBuilder model)
    {
        model.InChapter("Cab ride");
        model.Aggregate<Ride>();

        // From chapter 'Request a ride', actor ''.
        // A customer asks the company for a ride, now.
        model.Command<RequestRide>()
            .StartsStream<Ride>()
            .Emits<RideRequested>()
            .OnStream<Ride>()
            .LinksToSpecification("RequestRide/requests a ride", new SpecificationBody
            {
                Note = "The clock says 08:00:00. Dispatch starts to look for a cab",
                Act = SpecificationActDescriptor.HttpRequest("POST", "/rides", "RequestRide", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("RideRequested", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }) with { Stream = "Ride" },
                ],
            })
            .LinksToSpecification("RequestRide/does nothing the second time", new SpecificationBody
            {
                Note = "The answer is the same as the first time. Nothing is recorded, and it is no refusal",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/rides", "RequestRide", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("RequestRide/refuses the same ride from another address", new SpecificationBody
            {
                Note = "The customer corrected the address and sent the same ride id",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/rides", "RequestRide", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "7 Quay Street" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("This ride was already asked for, from 1 Quay Street in Harbour"),
                ],
            })
            .LinksToSpecification("RequestRide/refuses a zone dispatch does not know", new SpecificationBody
            {
                Act = SpecificationActDescriptor.HttpRequest("POST", "/rides", "RequestRide", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Moon", ["address"] = "1 Quay Street" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("There is no zone called Moon"),
                ],
            })
            .LinksToSpecification("RequestRide/refuses a ride with no address", new SpecificationBody
            {
                Act = SpecificationActDescriptor.HttpRequest("POST", "/rides", "RequestRide", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("A ride needs an address"),
                ],
            })
            .Describe("A customer asks the company for a ride, now.");

        // From chapter 'Offer the ride to a cab', actor ''.
        // Dispatch asks Fleet for a free cab and offers it the ride for 30 seconds. With no cab free it looks again in 30 seconds. After 10 minutes it looks no more.
        model.Automation("FindCab")
            .TriggeredBy("Cab finder", TriggerKind.MessageHandler)
            .Command<FindCab>()
            .Against<Ride>()
            .Emits<RideOffered>()
            .OnStream<Ride>()
            .Emits<NoCabFound>()
            .OnStream<Ride>()
            .LinksToSpecification("FindCab/offers the ride to the cab fleet finds", new SpecificationBody
            {
                Note = "The clock says 08:00:00. Fleet finds cab 12. Unless it is answered, the offer lapses at 08:00:36",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("FindCab", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("RideOffered", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }) with { Stream = "Ride" },
                ],
            })
            .LinksToSpecification("FindCab/offers it to the next cab after a no", new SpecificationBody
            {
                Note = "The clock says 08:00:11. Dispatch names cab 12 as one that said no, and Fleet finds cab 7",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("OfferTurnedDown") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["turnedDownBy"] = "Driver", ["turnedDownAt"] = "2027-01-04T08:00:11Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("FindCab", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["after"] = "01a2dfb6-5c00-7000-8000-0000000000f1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("RideOffered", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-e8a0-7000-8000-0000000000f7", ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["holdsUntil"] = "2027-01-04T08:00:41Z" }) with { Stream = "Ride" },
                ],
            })
            .LinksToSpecification("FindCab/offers it to the next cab after a lapse", new SpecificationBody
            {
                Note = "The clock says 08:00:36. Dispatch names cab 12 as asked already, and Fleet finds cab 7",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("OfferLapsed") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["lapsedAt"] = "2027-01-04T08:00:36Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("FindCab", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["after"] = "01a2dfb6-5c00-7000-8000-0000000000f1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("RideOffered", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-e8a0-7000-8000-0000000000f7", ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["holdsUntil"] = "2027-01-04T08:01:06Z" }) with { Stream = "Ride" },
                ],
            })
            .LinksToSpecification("FindCab/offers it to the same cab again when no other is free", new SpecificationBody
            {
                Note = "The clock says 08:00:36. Dispatch names cab 12 as asked already, and Fleet finds cab 12",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("OfferLapsed") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["lapsedAt"] = "2027-01-04T08:00:36Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("FindCab", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["after"] = "01a2dfb6-5c00-7000-8000-0000000000f1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("RideOffered", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-e8a0-7000-8000-0000000000f4", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:01:06Z" }) with { Stream = "Ride" },
                ],
            })
            .LinksToSpecification("FindCab/can ask a cab again after fleet refused", new SpecificationBody
            {
                Note = "The clock says 08:00:41. Dispatch names cab 12 as asked already, and not as one that said no. Fleet finds cab 12",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("OfferTurnedDown") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["turnedDownBy"] = "Fleet", ["turnedDownAt"] = "2027-01-04T08:00:11Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("FindCab", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["after"] = "01a2dfb6-5c00-7000-8000-0000000000f1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("RideOffered", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-e8a0-7000-8000-0000000000f4", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:01:11Z" }) with { Stream = "Ride" },
                ],
            })
            .LinksToSpecification("FindCab/looks again when no cab is free", new SpecificationBody
            {
                Note = "The clock says 08:00:00. Fleet finds no cab. Nothing is recorded, and FindCab is due again at 08:00:30. The same goes when Fleet does not answer",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("FindCab", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("FindCab/still looks a second before the 10 minutes are over", new SpecificationBody
            {
                Note = "The clock says 08:09:59. Fleet finds no cab. Nothing is recorded, and FindCab is due again at 08:10:29",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("FindCab", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("FindCab/gives up after 10 minutes", new SpecificationBody
            {
                Note = "The clock says 08:10:00. Dispatch does not ask Fleet any more, so a cab that is free makes no difference",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("FindCab", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("NoCabFound", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["gaveUpAt"] = "2027-01-04T08:10:00Z" }) with { Stream = "Ride" },
                ],
            })
            .LinksToSpecification("FindCab/does nothing while an offer is open", new SpecificationBody
            {
                Note = "The ride handles it and records nothing, and it is no refusal",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("FindCab", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("FindCab/does nothing once a cab has the ride", new SpecificationBody
            {
                Note = "The ride handles it and records nothing, and it is no refusal",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideAssigned") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["assignedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("FindCab", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["after"] = "01a2dfb6-5c00-7000-8000-0000000000f1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("FindCab/stops looking when the ride is cancelled", new SpecificationBody
            {
                Note = "The ride handles it and records nothing, and it is no refusal. Dispatch looks no more",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideCancelled") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["cancelledAt"] = "2027-01-04T08:00:20Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("FindCab", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("FindCab/ignores a look planned before the last offer", new SpecificationBody
            {
                Note = "The clock says 08:00:30. The ride handles it and records nothing, and it is no refusal. The look that follows the offer goes on with the ride",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("OfferTurnedDown") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["turnedDownBy"] = "Fleet", ["turnedDownAt"] = "2027-01-04T08:00:11Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("FindCab", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("FindCab/ignores an answer that names a cab whose driver said no", new SpecificationBody
            {
                Note = "The clock says 08:00:12. The answer was held up, and names cab 12. The ride records nothing, and FindCab is due again at 08:00:42",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("OfferTurnedDown") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["turnedDownBy"] = "Driver", ["turnedDownAt"] = "2027-01-04T08:00:11Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("FindCab", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["after"] = "01a2dfb6-5c00-7000-8000-0000000000f1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .Describe("Dispatch asks Fleet for a free cab and offers it the ride for 30 seconds. With no cab free it looks again in 30 seconds. After 10 minutes it looks no more.");

        // From chapter 'Assign the ride', actor ''.
        // A cab's yes reaches Dispatch, which alone decides who has the ride.
        model.Automation("AssignRide")
            .TriggeredBy("Fleet, by gRPC", TriggerKind.MessageHandler)
            .Command<AssignRide>()
            .Against<Ride>()
            .Emits<RideAssigned>()
            .OnStream<Ride>()
            .LinksToSpecification("AssignRide/assigns the ride to the cab that says yes", new SpecificationBody
            {
                Note = "The clock says 08:00:11. Dispatch confirms the ride to cab 12",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("AssignRide", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("RideAssigned", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["assignedAt"] = "2027-01-04T08:00:11Z" }) with { Stream = "Ride" },
                ],
            })
            .LinksToSpecification("AssignRide/takes a yes that was on its way for 5 seconds", new SpecificationBody
            {
                Note = "The clock says 08:00:34. Dispatch confirms the ride to cab 12",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("AssignRide", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("RideAssigned", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["assignedAt"] = "2027-01-04T08:00:34Z" }) with { Stream = "Ride" },
                ],
            })
            .LinksToSpecification("AssignRide/ignores a yes that comes after the lapse", new SpecificationBody
            {
                Note = "The ride records nothing, and Dispatch releases cab 12: Too late",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("OfferLapsed") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["lapsedAt"] = "2027-01-04T08:00:36Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("AssignRide", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("AssignRide/leaves the ride with the cab that has it", new SpecificationBody
            {
                Note = "The ride records nothing, and Dispatch releases cab 12: Too late",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("OfferLapsed") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["lapsedAt"] = "2027-01-04T08:00:36Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-e8a0-7000-8000-0000000000f7", ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["holdsUntil"] = "2027-01-04T08:01:06Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideAssigned") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["assignedAt"] = "2027-01-04T08:00:46Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("AssignRide", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("AssignRide/ignores a yes to an earlier offer to the same cab", new SpecificationBody
            {
                Note = "The ride records nothing, and Dispatch releases cab 12 from the first offer: Too late. The second stays open",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("OfferLapsed") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["lapsedAt"] = "2027-01-04T08:00:36Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-e8a0-7000-8000-0000000000f4", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:01:06Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("AssignRide", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("AssignRide/ignores a yes to a cancelled ride", new SpecificationBody
            {
                Note = "The ride records nothing, and Dispatch releases cab 12: Customer cancelled",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideCancelled") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["cancelledAt"] = "2027-01-04T08:00:08Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("AssignRide", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("AssignRide/tells a late cab only that it is too late", new SpecificationBody
            {
                Note = "The ride records nothing, and Dispatch releases cab 12: Too late. That the other cab can't come is not about cab 12",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("OfferLapsed") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["lapsedAt"] = "2027-01-04T08:00:36Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-e8a0-7000-8000-0000000000f7", ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["holdsUntil"] = "2027-01-04T08:01:06Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideAssigned") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["assignedAt"] = "2027-01-04T08:00:46Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideCancelled") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Cab can't come", ["cancelledAt"] = "2027-01-04T08:02:00Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("AssignRide", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("AssignRide/does nothing the second time", new SpecificationBody
            {
                Note = "The ride handles it and records nothing, and it is no refusal. Cab 12 is not released",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideAssigned") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["assignedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("AssignRide", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("AssignRide/refuses a ride dispatch does not know", new SpecificationBody
            {
                Act = SpecificationActDescriptor.MessageReceived("AssignRide", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-000000000a99", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("There is no such ride"),
                ],
            })
            .Describe("A cab's yes reaches Dispatch, which alone decides who has the ride.");

        // From chapter 'Take a cab's no', actor ''.
        // The driver declined, or Fleet refused the offer. Dispatch looks for the next cab at once.
        model.Automation("TurnDownOffer")
            .TriggeredBy("Fleet, by gRPC", TriggerKind.MessageHandler)
            .Command<TurnDownOffer>()
            .Against<Ride>()
            .Emits<OfferTurnedDown>()
            .OnStream<Ride>()
            .LinksToSpecification("TurnDownOffer/moves on when the driver declines", new SpecificationBody
            {
                Note = "The clock says 08:00:11. Dispatch looks for a cab again",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("TurnDownOffer", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["turnedDownBy"] = "Driver" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("OfferTurnedDown", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["turnedDownBy"] = "Driver", ["turnedDownAt"] = "2027-01-04T08:00:11Z" }) with { Stream = "Ride" },
                ],
            })
            .LinksToSpecification("TurnDownOffer/moves on when fleet refuses the offer", new SpecificationBody
            {
                Note = "The clock says 08:00:11. Fleet refused the offer, and no driver saw it. Dispatch looks for a cab again",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("TurnDownOffer", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["turnedDownBy"] = "Fleet" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("OfferTurnedDown", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["turnedDownBy"] = "Fleet", ["turnedDownAt"] = "2027-01-04T08:00:11Z" }) with { Stream = "Ride" },
                ],
            })
            .LinksToSpecification("TurnDownOffer/ignores a no that comes after the lapse", new SpecificationBody
            {
                Note = "The ride handles it and records nothing, and it is no refusal. Cab 7 keeps its offer",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("OfferLapsed") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["lapsedAt"] = "2027-01-04T08:00:36Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-e8a0-7000-8000-0000000000f7", ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["holdsUntil"] = "2027-01-04T08:01:06Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("TurnDownOffer", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["turnedDownBy"] = "Driver" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("TurnDownOffer/leaves a second offer to the same cab alone", new SpecificationBody
            {
                Note = "The ride handles it and records nothing, and it is no refusal. The second offer stays open",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("OfferLapsed") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["lapsedAt"] = "2027-01-04T08:00:36Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-e8a0-7000-8000-0000000000f4", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:01:06Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("TurnDownOffer", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["turnedDownBy"] = "Driver" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("TurnDownOffer/does nothing the second time", new SpecificationBody
            {
                Note = "The ride handles it and records nothing, and it is no refusal",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("OfferTurnedDown") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["turnedDownBy"] = "Driver", ["turnedDownAt"] = "2027-01-04T08:00:11Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("TurnDownOffer", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["turnedDownBy"] = "Driver" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("TurnDownOffer/refuses a ride dispatch does not know", new SpecificationBody
            {
                Act = SpecificationActDescriptor.MessageReceived("TurnDownOffer", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-000000000a99", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["turnedDownBy"] = "Driver" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("There is no such ride"),
                ],
            })
            .Describe("The driver declined, or Fleet refused the offer. Dispatch looks for the next cab at once.");

        // From chapter 'Let an offer lapse', actor ''.
        // Nobody answered in 30 seconds. Dispatch waits 6 more, for a yes that is still on its way, and then looks for a cab again.
        model.Automation("LapseOffer")
            .TriggeredBy("The ride's own timer", TriggerKind.MessageHandler)
            .Command<LapseOffer>()
            .Against<Ride>()
            .Emits<OfferLapsed>()
            .OnStream<Ride>()
            .LinksToSpecification("LapseOffer/lets the offer lapse after 36 seconds", new SpecificationBody
            {
                Note = "The clock says 08:00:36. Dispatch looks for a cab again",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("LapseOffer", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("OfferLapsed", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["lapsedAt"] = "2027-01-04T08:00:36Z" }) with { Stream = "Ride" },
                ],
            })
            .LinksToSpecification("LapseOffer/does nothing once the ride is assigned", new SpecificationBody
            {
                Note = "The ride handles it and records nothing, and it is no refusal",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideAssigned") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["assignedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("LapseOffer", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("LapseOffer/leaves the next cab s offer alone", new SpecificationBody
            {
                Note = "The ride handles it and records nothing, and it is no refusal. Cab 7 keeps its offer",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("OfferTurnedDown") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["turnedDownBy"] = "Driver", ["turnedDownAt"] = "2027-01-04T08:00:11Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-e8a0-7000-8000-0000000000f7", ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["holdsUntil"] = "2027-01-04T08:00:41Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("LapseOffer", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("LapseOffer/leaves a second offer to the same cab alone", new SpecificationBody
            {
                Note = "The ride handles it and records nothing, and it is no refusal. The second offer stays open",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("OfferTurnedDown") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["turnedDownBy"] = "Fleet", ["turnedDownAt"] = "2027-01-04T08:00:01Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-e8a0-7000-8000-0000000000f4", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:32Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("LapseOffer", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("LapseOffer/does nothing once the ride is cancelled", new SpecificationBody
            {
                Note = "The ride handles it and records nothing, and it is no refusal",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideCancelled") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["cancelledAt"] = "2027-01-04T08:00:20Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("LapseOffer", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .Describe("Nobody answered in 30 seconds. Dispatch waits 6 more, for a yes that is still on its way, and then looks for a cab again.");

        // From chapter 'Record the pick-up', actor ''.
        // Dispatch hears that the customer is on board.
        model.Automation("RecordPickUp")
            .TriggeredBy("Fleet, by gRPC", TriggerKind.MessageHandler)
            .Command<RecordPickUp>()
            .Against<Ride>()
            .Emits<RideStarted>()
            .OnStream<Ride>()
            .LinksToSpecification("RecordPickUp/starts the ride", new SpecificationBody
            {
                Note = "The clock says 08:10:05",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideAssigned") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["assignedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("RecordPickUp", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["pickedUpAt"] = "2027-01-04T08:10:00Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("RideStarted", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["startedAt"] = "2027-01-04T08:10:00Z" }) with { Stream = "Ride" },
                ],
            })
            .LinksToSpecification("RecordPickUp/goes on when a cancel crossed the pick up", new SpecificationBody
            {
                Note = "The cab ignores the release that the cancel sent it",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideAssigned") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["assignedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideCancelled") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["cancelledAt"] = "2027-01-04T08:10:01Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("RecordPickUp", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["pickedUpAt"] = "2027-01-04T08:10:00Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("RideStarted", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["startedAt"] = "2027-01-04T08:10:00Z" }) with { Stream = "Ride" },
                ],
            })
            .LinksToSpecification("RecordPickUp/ignores a pick up that comes after the drop off", new SpecificationBody
            {
                Note = "The ride handles it and records nothing, and it is no refusal",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideAssigned") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["assignedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideCompleted") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["completedAt"] = "2027-01-04T08:25:00Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("RecordPickUp", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["pickedUpAt"] = "2027-01-04T08:10:00Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("RecordPickUp/ignores a cab that does not have the ride", new SpecificationBody
            {
                Note = "The ride handles it and records nothing, and it is no refusal",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-e8a0-7000-8000-0000000000f7", ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideAssigned") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["assignedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("RecordPickUp", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["pickedUpAt"] = "2027-01-04T08:10:00Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("RecordPickUp/does nothing the second time", new SpecificationBody
            {
                Note = "The ride handles it and records nothing, and it is no refusal",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideAssigned") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["assignedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideStarted") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["startedAt"] = "2027-01-04T08:10:00Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("RecordPickUp", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["pickedUpAt"] = "2027-01-04T08:10:00Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("RecordPickUp/refuses a ride dispatch does not know", new SpecificationBody
            {
                Act = SpecificationActDescriptor.MessageReceived("RecordPickUp", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-000000000a99", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["pickedUpAt"] = "2027-01-04T08:10:00Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("There is no such ride"),
                ],
            })
            .Describe("Dispatch hears that the customer is on board.");

        // From chapter 'Record the drop-off', actor ''.
        // Dispatch hears that the ride is done.
        model.Automation("RecordDropOff")
            .TriggeredBy("Fleet, by gRPC", TriggerKind.MessageHandler)
            .Command<RecordDropOff>()
            .Against<Ride>()
            .Emits<RideCompleted>()
            .OnStream<Ride>()
            .LinksToSpecification("RecordDropOff/completes the ride", new SpecificationBody
            {
                Note = "The clock says 08:25:05",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideAssigned") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["assignedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideStarted") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["startedAt"] = "2027-01-04T08:10:00Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("RecordDropOff", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["droppedOffAt"] = "2027-01-04T08:25:00Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("RideCompleted", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["completedAt"] = "2027-01-04T08:25:00Z" }) with { Stream = "Ride" },
                ],
            })
            .LinksToSpecification("RecordDropOff/completes a ride whose pick up has not come yet", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideAssigned") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["assignedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("RecordDropOff", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["droppedOffAt"] = "2027-01-04T08:25:00Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("RideCompleted", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["completedAt"] = "2027-01-04T08:25:00Z" }) with { Stream = "Ride" },
                ],
            })
            .LinksToSpecification("RecordDropOff/completes a ride whose cancel crossed the pick up", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideAssigned") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["assignedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideCancelled") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["cancelledAt"] = "2027-01-04T08:10:01Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("RecordDropOff", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["droppedOffAt"] = "2027-01-04T08:25:00Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("RideCompleted", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["completedAt"] = "2027-01-04T08:25:00Z" }) with { Stream = "Ride" },
                ],
            })
            .LinksToSpecification("RecordDropOff/ignores a cab that does not have the ride", new SpecificationBody
            {
                Note = "The ride handles it and records nothing, and it is no refusal",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-e8a0-7000-8000-0000000000f7", ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideAssigned") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["assignedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("RecordDropOff", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["droppedOffAt"] = "2027-01-04T08:25:00Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("RecordDropOff/does nothing the second time", new SpecificationBody
            {
                Note = "The ride handles it and records nothing, and it is no refusal",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideAssigned") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["assignedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideStarted") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["startedAt"] = "2027-01-04T08:10:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideCompleted") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["completedAt"] = "2027-01-04T08:25:00Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("RecordDropOff", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["droppedOffAt"] = "2027-01-04T08:25:00Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("RecordDropOff/refuses a ride dispatch does not know", new SpecificationBody
            {
                Act = SpecificationActDescriptor.MessageReceived("RecordDropOff", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-000000000a99", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["droppedOffAt"] = "2027-01-04T08:25:00Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("There is no such ride"),
                ],
            })
            .Describe("Dispatch hears that the ride is done.");

        // From chapter 'Cancel a ride', actor ''.
        // The customer or the office cancels, until the pick-up. The reason says why: Customer cancelled, No-show, or Cab can't come.
        model.Command<CancelRide>()
            .Against<Ride>()
            .Emits<RideCancelled>()
            .OnStream<Ride>()
            .LinksToSpecification("CancelRide/cancels while dispatch looks for a cab", new SpecificationBody
            {
                Note = "The clock says 08:04:00",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/rides/{rideId}/cancel", "CancelRide", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled" }, new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("RideCancelled", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["cancelledAt"] = "2027-01-04T08:04:00Z" }) with { Stream = "Ride" },
                ],
            })
            .LinksToSpecification("CancelRide/takes an open offer back", new SpecificationBody
            {
                Note = "The clock says 08:00:20. Dispatch releases cab 12: Customer cancelled",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/rides/{rideId}/cancel", "CancelRide", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled" }, new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("RideCancelled", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["cancelledAt"] = "2027-01-04T08:00:20Z" }) with { Stream = "Ride" },
                ],
            })
            .LinksToSpecification("CancelRide/frees the cab that is on its way", new SpecificationBody
            {
                Note = "The clock says 08:04:00. Dispatch releases cab 12: Customer cancelled",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideAssigned") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["assignedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/rides/{rideId}/cancel", "CancelRide", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled" }, new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("RideCancelled", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["cancelledAt"] = "2027-01-04T08:04:00Z" }) with { Stream = "Ride" },
                ],
            })
            .LinksToSpecification("CancelRide/records a no show", new SpecificationBody
            {
                Note = "The clock says 08:15:00. Dispatch releases cab 12: No-show",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideAssigned") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["assignedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/rides/{rideId}/cancel", "CancelRide", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "No-show" }, new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("RideCancelled", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "No-show", ["cancelledAt"] = "2027-01-04T08:15:00Z" }) with { Stream = "Ride" },
                ],
            })
            .LinksToSpecification("CancelRide/refuses a no show before a cab has the ride", new SpecificationBody
            {
                Note = "The clock says 08:00:20. Cab can't come is refused in the same way",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/rides/{rideId}/cancel", "CancelRide", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "No-show" }, new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("No cab has this ride yet"),
                ],
            })
            .LinksToSpecification("CancelRide/refuses once the customer is on board", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideAssigned") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["assignedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideStarted") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["startedAt"] = "2027-01-04T08:10:00Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/rides/{rideId}/cancel", "CancelRide", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled" }, new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("The customer is on board"),
                ],
            })
            .LinksToSpecification("CancelRide/refuses a second cancel once the customer got in all the same", new SpecificationBody
            {
                Note = "The first cancel crossed the pick-up",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideAssigned") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["assignedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideCancelled") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["cancelledAt"] = "2027-01-04T08:10:01Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideStarted") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["startedAt"] = "2027-01-04T08:10:00Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/rides/{rideId}/cancel", "CancelRide", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled" }, new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("The customer is on board"),
                ],
            })
            .LinksToSpecification("CancelRide/refuses a ride that is over", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideAssigned") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["assignedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideStarted") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["startedAt"] = "2027-01-04T08:10:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideCompleted") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["completedAt"] = "2027-01-04T08:25:00Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/rides/{rideId}/cancel", "CancelRide", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled" }, new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("The ride is over"),
                ],
            })
            .LinksToSpecification("CancelRide/refuses a ride that no cab was found for", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("NoCabFound") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["gaveUpAt"] = "2027-01-04T08:10:00Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/rides/{rideId}/cancel", "CancelRide", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled" }, new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("The ride is over"),
                ],
            })
            .LinksToSpecification("CancelRide/refuses a reason dispatch does not know", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/rides/{rideId}/cancel", "CancelRide", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Rain" }, new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("There is no reason called Rain"),
                ],
            })
            .LinksToSpecification("CancelRide/refuses another reason once the ride is cancelled", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideAssigned") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["assignedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideCancelled") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["cancelledAt"] = "2027-01-04T08:04:00Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/rides/{rideId}/cancel", "CancelRide", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "No-show" }, new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("This ride was already cancelled: Customer cancelled"),
                ],
            })
            .LinksToSpecification("CancelRide/does nothing the second time", new SpecificationBody
            {
                Note = "The ride handles it and records nothing, and it is no refusal",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideCancelled") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["cancelledAt"] = "2027-01-04T08:04:00Z" }, Stream = "Ride" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/rides/{rideId}/cancel", "CancelRide", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled" }, new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("CancelRide/refuses a ride dispatch does not know", new SpecificationBody
            {
                Act = SpecificationActDescriptor.HttpRequest("POST", "/rides/{rideId}/cancel", "CancelRide", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-000000000a99", ["reason"] = "Customer cancelled" }, new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-000000000a99" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("There is no such ride"),
                ],
            })
            .Describe("The customer or the office cancels, until the pick-up. The reason says why: Customer cancelled, No-show, or Cab can't come.");

        // From chapter 'See a ride', actor ''.
        // The customer and the office see how a ride stands.
        model.View<RideStatus>()
            .On<RideRequested>()
            .On<RideOffered>()
            .On<RideAssigned>()
            .On<RideStarted>()
            .On<RideCompleted>()
            .On<RideCancelled>()
            .On<NoCabFound>()
            .LinksToSpecification("RideStatus/shows that dispatch is looking for a cab", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("RideStatus", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["status"] = "Looking for a cab", ["zone"] = "Harbour", ["address"] = "1 Quay Street" }),
                ],
            })
            .LinksToSpecification("RideStatus/says nothing of an offer", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("RideStatus", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["status"] = "Looking for a cab", ["zone"] = "Harbour", ["address"] = "1 Quay Street" }),
                ],
            })
            .LinksToSpecification("RideStatus/shows which cab is on its way", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideAssigned") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["assignedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Ride" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("RideStatus", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["status"] = "On the way", ["cabNumber"] = "12", ["zone"] = "Harbour", ["address"] = "1 Quay Street" }),
                ],
            })
            .LinksToSpecification("RideStatus/shows a ride under way", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideAssigned") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["assignedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideStarted") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["startedAt"] = "2027-01-04T08:10:00Z" }, Stream = "Ride" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("RideStatus", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["status"] = "On board", ["cabNumber"] = "12", ["zone"] = "Harbour", ["address"] = "1 Quay Street" }),
                ],
            })
            .LinksToSpecification("RideStatus/shows a completed ride", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideAssigned") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["assignedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideStarted") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["startedAt"] = "2027-01-04T08:10:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideCompleted") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["completedAt"] = "2027-01-04T08:25:00Z" }, Stream = "Ride" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("RideStatus", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["status"] = "Dropped off", ["cabNumber"] = "12", ["zone"] = "Harbour", ["address"] = "1 Quay Street" }),
                ],
            })
            .LinksToSpecification("RideStatus/shows a cancelled ride", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideCancelled") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["cancelledAt"] = "2027-01-04T08:04:00Z" }, Stream = "Ride" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("RideStatus", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["status"] = "Cancelled", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["reason"] = "Customer cancelled" }),
                ],
            })
            .LinksToSpecification("RideStatus/shows a ride that goes on after a cancel", new SpecificationBody
            {
                Note = "The cancel crossed the pick-up, and the customer is on board. So the reason goes",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideAssigned") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["assignedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideCancelled") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["cancelledAt"] = "2027-01-04T08:10:01Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideStarted") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["startedAt"] = "2027-01-04T08:10:00Z" }, Stream = "Ride" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("RideStatus", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["status"] = "On board", ["cabNumber"] = "12", ["zone"] = "Harbour", ["address"] = "1 Quay Street" }),
                ],
            })
            .LinksToSpecification("RideStatus/shows a completed ride whose cancel crossed the pick up", new SpecificationBody
            {
                Note = "The drop-off came before the pick-up, so the ride never began here. The reason goes too",
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideAssigned") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["assignedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideCancelled") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["cancelledAt"] = "2027-01-04T08:10:01Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("RideCompleted") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["completedAt"] = "2027-01-04T08:25:00Z" }, Stream = "Ride" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("RideStatus", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["status"] = "Dropped off", ["cabNumber"] = "12", ["zone"] = "Harbour", ["address"] = "1 Quay Street" }),
                ],
            })
            .LinksToSpecification("RideStatus/shows that no cab was found", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
                    new GivenEventDescriptor("NoCabFound") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["gaveUpAt"] = "2027-01-04T08:10:00Z" }, Stream = "Ride" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("RideStatus", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["status"] = "No cab found", ["zone"] = "Harbour", ["address"] = "1 Quay Street" }),
                ],
            })
            .Describe("The customer and the office see how a ride stands.");

        // The fields the board declares, so the model carries them before the code does (jasperfx#1299).
        // Once a type has members, what the code says wins; a field declared here that the code lacks is a hotspot.
        model.Shape<Ride>()
            .Field("Id").OfType<Guid>().Identity();

        model.Shape<RequestRide>()
            .Field("RideId").OfType<Guid>().Identity()
            .Field("Zone").OfType<string>()
            .Field("Address").OfType<string>();

        model.Shape<FindCab>()
            .Field("RideId").OfType<Guid>().Identity();

        model.Shape<AssignRide>()
            .Field("RideId").OfType<Guid>().Identity()
            .Field("OfferId").OfType<Guid>()
            .Field("CabId").OfType<Guid>();

        model.Shape<TurnDownOffer>()
            .Field("RideId").OfType<Guid>().Identity()
            .Field("OfferId").OfType<Guid>()
            .Field("CabId").OfType<Guid>()
            .Field("TurnedDownBy").OfType<string>();

        model.Shape<LapseOffer>()
            .Field("RideId").OfType<Guid>().Identity()
            .Field("OfferId").OfType<Guid>();

        model.Shape<RecordPickUp>()
            .Field("RideId").OfType<Guid>().Identity()
            .Field("CabId").OfType<Guid>()
            .Field("PickedUpAt").OfType<DateTimeOffset>();

        model.Shape<RecordDropOff>()
            .Field("RideId").OfType<Guid>().Identity()
            .Field("CabId").OfType<Guid>()
            .Field("DroppedOffAt").OfType<DateTimeOffset>();

        model.Shape<CancelRide>()
            .Field("RideId").OfType<Guid>().Identity()
            .Field("Reason").OfType<string>();

        model.Shape<RideRequested>()
            .Field("RideId").OfType<Guid>().Identity()
            .Field("Zone").OfType<string>()
            .Field("Address").OfType<string>()
            .Field("RequestedAt").OfType<DateTimeOffset>();

        model.Shape<RideOffered>()
            .Field("RideId").OfType<Guid>().Identity()
            .Field("OfferId").OfType<Guid>()
            .Field("CabId").OfType<Guid>()
            .Field("CabNumber").OfType<int>()
            .Field("HoldsUntil").OfType<DateTimeOffset>();

        model.Shape<NoCabFound>()
            .Field("RideId").OfType<Guid>().Identity()
            .Field("GaveUpAt").OfType<DateTimeOffset>();

        model.Shape<RideAssigned>()
            .Field("RideId").OfType<Guid>().Identity()
            .Field("CabId").OfType<Guid>()
            .Field("CabNumber").OfType<int>()
            .Field("AssignedAt").OfType<DateTimeOffset>();

        model.Shape<OfferTurnedDown>()
            .Field("RideId").OfType<Guid>().Identity()
            .Field("OfferId").OfType<Guid>()
            .Field("CabId").OfType<Guid>()
            .Field("TurnedDownBy").OfType<string>()
            .Field("TurnedDownAt").OfType<DateTimeOffset>();

        model.Shape<OfferLapsed>()
            .Field("RideId").OfType<Guid>().Identity()
            .Field("OfferId").OfType<Guid>()
            .Field("CabId").OfType<Guid>()
            .Field("LapsedAt").OfType<DateTimeOffset>();

        model.Shape<RideStarted>()
            .Field("RideId").OfType<Guid>().Identity()
            .Field("CabId").OfType<Guid>()
            .Field("StartedAt").OfType<DateTimeOffset>();

        model.Shape<RideCompleted>()
            .Field("RideId").OfType<Guid>().Identity()
            .Field("CabId").OfType<Guid>()
            .Field("CompletedAt").OfType<DateTimeOffset>();

        model.Shape<RideCancelled>()
            .Field("RideId").OfType<Guid>().Identity()
            .Field("Reason").OfType<string>()
            .Field("CancelledAt").OfType<DateTimeOffset>();

        model.Shape<RideStatus>()
            .Field("RideId").OfType<Guid>().Identity()
            .Field("Status").OfType<string>()
            .Field("CabNumber").OfType<int>().Optional()
            .Field("Zone").OfType<string>()
            .Field("Address").OfType<string>()
            .Field("Reason").OfType<string>().Optional();
    }
}
