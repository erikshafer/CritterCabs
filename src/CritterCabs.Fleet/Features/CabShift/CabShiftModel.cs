// Imported from an eventmodelers.ai board by `critterstack import-event-model`.
//
// This is ordinary C# and nothing regenerates it. The segmentation an import performs is a
// set of reported guesses, so a wrong guess is a one-line edit here rather than a re-import.

using System;
using System.Collections.Generic;
using JasperFx.Events.EventModeling;
using CritterCabs.Fleet.CabRide;

namespace CritterCabs.Fleet.CabShift;

public class CabShiftModel : EventModelDefinition
{
    public override void Configure(EventModelBuilder model)
    {
        model.InChapter("Cab shift");
        model.ForAggregate<Cab>();
        model.Aggregate<Driver>();

        // From chapter 'Commission a cab', actor ''.
        // The office commissions one of the company's cabs.
        model.Command<CommissionCab>()
            .StartsStream<Cab>()
            .Emits<CabCommissioned>()
            .OnStream<Cab>()
            .LinksToSpecification("CommissionCab/commissions a cab", new SpecificationBody
            {
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs", "CommissionCab", new Dictionary<string, string> { ["cabNumber"] = "12", ["sentAt"] = "2027-01-01T09:00:00Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("CabCommissioned", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }) with { Stream = "Cab" },
                ],
            })
            .LinksToSpecification("CommissionCab/refuses a number that is in use", new SpecificationBody
            {
                Note = "The refusal gives the cab's id too, for an office that never got the answer to its first call",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs", "CommissionCab", new Dictionary<string, string> { ["cabNumber"] = "12", ["sentAt"] = "2027-01-01T09:00:00Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("There is already a cab 12"),
                ],
            })
            .LinksToSpecification("CommissionCab/refuses the second of two at the same instant", new SpecificationBody
            {
                Note = "Another call commissions cab 12 at the same instant, after this one has looked for the number",
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs", "CommissionCab", new Dictionary<string, string> { ["cabNumber"] = "12", ["sentAt"] = "2027-01-01T09:00:00Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("There is already a cab 12"),
                ],
            })
            .Describe("The office commissions one of the company's cabs.");

        // From chapter 'Onboard a driver', actor ''.
        // The office onboards a driver, by number and with no name.
        model.Command<OnboardDriver>()
            .StartsStream<Driver>()
            .Emits<DriverOnboarded>()
            .OnStream<Driver>()
            .LinksToSpecification("OnboardDriver/onboards a driver", new SpecificationBody
            {
                Act = SpecificationActDescriptor.HttpRequest("POST", "/drivers", "OnboardDriver", new Dictionary<string, string> { ["driverNumber"] = "4", ["sentAt"] = "2027-01-01T09:00:00Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("DriverOnboarded", new Dictionary<string, string> { ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["onboardedAt"] = "2027-01-01T09:00:00Z" }) with { Stream = "Driver" },
                ],
            })
            .LinksToSpecification("OnboardDriver/refuses a number that is in use", new SpecificationBody
            {
                Note = "The refusal gives the driver's id too, for an office that never got the answer to its first call",
                GivenEvents =
                [
                    new GivenEventDescriptor("DriverOnboarded") { Values = new Dictionary<string, string> { ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["onboardedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Driver" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/drivers", "OnboardDriver", new Dictionary<string, string> { ["driverNumber"] = "4", ["sentAt"] = "2027-01-01T09:00:00Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("There is already a driver 4"),
                ],
            })
            .LinksToSpecification("OnboardDriver/refuses the second of two at the same instant", new SpecificationBody
            {
                Note = "Another call onboards driver 4 at the same instant, after this one has looked for the number",
                Act = SpecificationActDescriptor.HttpRequest("POST", "/drivers", "OnboardDriver", new Dictionary<string, string> { ["driverNumber"] = "4", ["sentAt"] = "2027-01-01T09:00:00Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("There is already a driver 4"),
                ],
            })
            .Describe("The office onboards a driver, by number and with no name.");

        // From chapter 'Install a terminal', actor ''.
        // The office installs a cab's terminal, so that no other cab can use it.
        model.Command<InstallTerminal>()
            .Emits<TerminalInstalled>()
            .OnStream<Cab>()
            .LinksToSpecification("InstallTerminal/installs a cab s terminal", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("PUT", "/cabs/{cabId}/terminal", "InstallTerminal", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["terminalId"] = "01a2d07a-3680-7000-8000-000000000e12", ["sentAt"] = "2027-01-01T09:05:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("TerminalInstalled", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["terminalId"] = "01a2d07a-3680-7000-8000-000000000e12", ["installedAt"] = "2027-01-01T09:05:00Z" }) with { Stream = "Cab" },
                ],
            })
            .LinksToSpecification("InstallTerminal/replaces a cab s terminal", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("TerminalInstalled") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["terminalId"] = "01a2d07a-3680-7000-8000-000000000e12", ["installedAt"] = "2027-01-01T09:05:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("PUT", "/cabs/{cabId}/terminal", "InstallTerminal", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["terminalId"] = "01a2d07a-3680-7000-8000-000000000e13", ["sentAt"] = "2027-01-01T09:05:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("TerminalInstalled", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["terminalId"] = "01a2d07a-3680-7000-8000-000000000e13", ["installedAt"] = "2027-01-01T09:05:00Z" }) with { Stream = "Cab" },
                ],
            })
            .LinksToSpecification("InstallTerminal/refuses a terminal that belongs to another cab", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("TerminalInstalled") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["terminalId"] = "01a2d07a-3680-7000-8000-0000000000e7", ["installedAt"] = "2027-01-01T09:05:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("PUT", "/cabs/{cabId}/terminal", "InstallTerminal", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["terminalId"] = "01a2d07a-3680-7000-8000-0000000000e7", ["sentAt"] = "2027-01-01T09:05:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("This terminal is installed in cab 7"),
                ],
            })
            .LinksToSpecification("InstallTerminal/does nothing the second time", new SpecificationBody
            {
                Note = "The cab handles it and records nothing, and it is no refusal",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("TerminalInstalled") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["terminalId"] = "01a2d07a-3680-7000-8000-000000000e12", ["installedAt"] = "2027-01-01T09:05:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("PUT", "/cabs/{cabId}/terminal", "InstallTerminal", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["terminalId"] = "01a2d07a-3680-7000-8000-000000000e12", ["sentAt"] = "2027-01-01T09:05:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("InstallTerminal/ignores a terminal that got past the check", new SpecificationBody
            {
                Note = "The message reaches the cab itself. The cab handles it and records nothing",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("TerminalInstalled") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["terminalId"] = "01a2d07a-3680-7000-8000-0000000000e7", ["installedAt"] = "2027-01-01T09:05:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("InstallTerminal", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["terminalId"] = "01a2d07a-3680-7000-8000-0000000000e7", ["sentAt"] = "2027-01-01T09:05:00Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("InstallTerminal/refuses a cab fleet does not know", new SpecificationBody
            {
                Act = SpecificationActDescriptor.HttpRequest("PUT", "/cabs/{cabId}/terminal", "InstallTerminal", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c99", ["terminalId"] = "01a2d07a-3680-7000-8000-000000000e12", ["sentAt"] = "2027-01-01T09:05:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c99" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("There is no such cab"),
                ],
            })
            .Describe("The office installs a cab's terminal, so that no other cab can use it.");

        // From chapter 'Start a shift', actor ''.
        // A driver takes a cab out.
        model.Command<StartShift>()
            .Emits<ShiftStarted>()
            .OnStream<Cab>()
            .LinksToSpecification("StartShift/starts a shift", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("TerminalInstalled") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["terminalId"] = "01a2d07a-3680-7000-8000-000000000e12", ["installedAt"] = "2027-01-01T09:05:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("DriverOnboarded") { Values = new Dictionary<string, string> { ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["onboardedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Driver" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/shifts", "StartShift", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["terminalId"] = "01a2d07a-3680-7000-8000-000000000e12", ["zone"] = "Harbour", ["sentAt"] = "2027-01-04T06:00:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("ShiftStarted", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }) with { Stream = "Cab" },
                ],
            })
            .LinksToSpecification("StartShift/starts the next shift", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("TerminalInstalled") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["terminalId"] = "01a2d07a-3680-7000-8000-000000000e12", ["installedAt"] = "2027-01-01T09:05:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("DriverOnboarded") { Values = new Dictionary<string, string> { ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["onboardedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Driver" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftEnded") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["endedAt"] = "2027-01-04T18:00:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/shifts", "StartShift", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2e46e-db00-7000-8000-000000000002", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["terminalId"] = "01a2d07a-3680-7000-8000-000000000e12", ["zone"] = "Harbour", ["sentAt"] = "2027-01-05T06:00:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("ShiftStarted", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2e46e-db00-7000-8000-000000000002", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-05T06:00:00Z" }) with { Stream = "Cab" },
                ],
            })
            .LinksToSpecification("StartShift/refuses a second shift while one is open", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("TerminalInstalled") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["terminalId"] = "01a2d07a-3680-7000-8000-000000000e12", ["installedAt"] = "2027-01-01T09:05:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("DriverOnboarded") { Values = new Dictionary<string, string> { ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["onboardedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Driver" },
                    new GivenEventDescriptor("DriverOnboarded") { Values = new Dictionary<string, string> { ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d9", ["driverNumber"] = "9", ["onboardedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Driver" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/shifts", "StartShift", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2e46e-db00-7000-8000-000000000002", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d9", ["terminalId"] = "01a2d07a-3680-7000-8000-000000000e12", ["zone"] = "Harbour", ["sentAt"] = "2027-01-04T07:00:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("Cab 12 is already on shift"),
                ],
            })
            .LinksToSpecification("StartShift/refuses a driver who is on shift in another cab", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("TerminalInstalled") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["terminalId"] = "01a2d07a-3680-7000-8000-000000000e12", ["installedAt"] = "2027-01-01T09:05:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("DriverOnboarded") { Values = new Dictionary<string, string> { ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["onboardedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Driver" },
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("TerminalInstalled") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["terminalId"] = "01a2d07a-3680-7000-8000-0000000000e7", ["installedAt"] = "2027-01-01T09:05:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["shiftId"] = "01a2df3f-5740-7000-8000-000000000003", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/shifts", "StartShift", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["terminalId"] = "01a2d07a-3680-7000-8000-000000000e12", ["zone"] = "Harbour", ["sentAt"] = "2027-01-04T07:00:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("Driver 4 is on shift in cab 7"),
                ],
            })
            .LinksToSpecification("StartShift/refuses a terminal that belongs to another cab", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("TerminalInstalled") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["terminalId"] = "01a2d07a-3680-7000-8000-000000000e12", ["installedAt"] = "2027-01-01T09:05:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("DriverOnboarded") { Values = new Dictionary<string, string> { ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["onboardedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Driver" },
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("TerminalInstalled") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["terminalId"] = "01a2d07a-3680-7000-8000-0000000000e7", ["installedAt"] = "2027-01-01T09:05:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/shifts", "StartShift", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["terminalId"] = "01a2d07a-3680-7000-8000-0000000000e7", ["zone"] = "Harbour", ["sentAt"] = "2027-01-04T06:00:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("This terminal is installed in cab 7"),
                ],
            })
            .LinksToSpecification("StartShift/refuses a terminal that was replaced", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("TerminalInstalled") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["terminalId"] = "01a2d07a-3680-7000-8000-000000000e12", ["installedAt"] = "2027-01-01T09:05:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("TerminalInstalled") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["terminalId"] = "01a2d07a-3680-7000-8000-000000000e13", ["installedAt"] = "2027-01-01T09:10:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("DriverOnboarded") { Values = new Dictionary<string, string> { ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["onboardedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Driver" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/shifts", "StartShift", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["terminalId"] = "01a2d07a-3680-7000-8000-000000000e12", ["zone"] = "Harbour", ["sentAt"] = "2027-01-04T06:00:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("There is no such terminal"),
                ],
            })
            .LinksToSpecification("StartShift/refuses a terminal fleet does not know", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("TerminalInstalled") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["terminalId"] = "01a2d07a-3680-7000-8000-000000000e12", ["installedAt"] = "2027-01-01T09:05:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("DriverOnboarded") { Values = new Dictionary<string, string> { ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["onboardedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Driver" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/shifts", "StartShift", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["terminalId"] = "01a2d07a-3680-7000-8000-000000000e99", ["zone"] = "Harbour", ["sentAt"] = "2027-01-04T06:00:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("There is no such terminal"),
                ],
            })
            .LinksToSpecification("StartShift/refuses a cab fleet does not know", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("DriverOnboarded") { Values = new Dictionary<string, string> { ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["onboardedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Driver" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/shifts", "StartShift", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c99", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["terminalId"] = "01a2d07a-3680-7000-8000-000000000e12", ["zone"] = "Harbour", ["sentAt"] = "2027-01-04T06:00:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c99" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("There is no such cab"),
                ],
            })
            .LinksToSpecification("StartShift/refuses a driver fleet does not know", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("TerminalInstalled") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["terminalId"] = "01a2d07a-3680-7000-8000-000000000e12", ["installedAt"] = "2027-01-01T09:05:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/shifts", "StartShift", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-000000000d99", ["terminalId"] = "01a2d07a-3680-7000-8000-000000000e12", ["zone"] = "Harbour", ["sentAt"] = "2027-01-04T06:00:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("There is no such driver"),
                ],
            })
            .LinksToSpecification("StartShift/refuses a zone fleet does not know", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("TerminalInstalled") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["terminalId"] = "01a2d07a-3680-7000-8000-000000000e12", ["installedAt"] = "2027-01-01T09:05:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("DriverOnboarded") { Values = new Dictionary<string, string> { ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["onboardedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Driver" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/shifts", "StartShift", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["terminalId"] = "01a2d07a-3680-7000-8000-000000000e12", ["zone"] = "Moon", ["sentAt"] = "2027-01-04T06:00:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("There is no zone called Moon"),
                ],
            })
            .LinksToSpecification("StartShift/ignores a second shift that got past the check", new SpecificationBody
            {
                Note = "The message reaches the cab itself. The cab handles it and records nothing",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("TerminalInstalled") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["terminalId"] = "01a2d07a-3680-7000-8000-000000000e12", ["installedAt"] = "2027-01-01T09:05:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("DriverOnboarded") { Values = new Dictionary<string, string> { ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["onboardedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Driver" },
                    new GivenEventDescriptor("DriverOnboarded") { Values = new Dictionary<string, string> { ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d9", ["driverNumber"] = "9", ["onboardedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Driver" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("StartShift", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2e46e-db00-7000-8000-000000000002", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d9", ["terminalId"] = "01a2d07a-3680-7000-8000-000000000e12", ["zone"] = "Harbour", ["sentAt"] = "2027-01-04T07:00:00Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("StartShift/ignores a driver who got past the check", new SpecificationBody
            {
                Note = "Cab 7 recorded its start after the check. The message reaches the cab itself. The cab handles it and records nothing",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("TerminalInstalled") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["terminalId"] = "01a2d07a-3680-7000-8000-000000000e12", ["installedAt"] = "2027-01-01T09:05:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("DriverOnboarded") { Values = new Dictionary<string, string> { ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["onboardedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Driver" },
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("TerminalInstalled") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["terminalId"] = "01a2d07a-3680-7000-8000-0000000000e7", ["installedAt"] = "2027-01-01T09:05:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["shiftId"] = "01a2df3f-5740-7000-8000-000000000003", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("StartShift", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["terminalId"] = "01a2d07a-3680-7000-8000-000000000e12", ["zone"] = "Harbour", ["sentAt"] = "2027-01-04T07:00:00Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("StartShift/does nothing the second time", new SpecificationBody
            {
                Note = "The cab handles it and records nothing, and it is no refusal",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("TerminalInstalled") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["terminalId"] = "01a2d07a-3680-7000-8000-000000000e12", ["installedAt"] = "2027-01-01T09:05:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("DriverOnboarded") { Values = new Dictionary<string, string> { ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["onboardedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Driver" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/shifts", "StartShift", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["terminalId"] = "01a2d07a-3680-7000-8000-000000000e12", ["zone"] = "Harbour", ["sentAt"] = "2027-01-04T06:00:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("StartShift/does not start an ended shift again", new SpecificationBody
            {
                Note = "The cab handles it and records nothing, and it is no refusal",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("TerminalInstalled") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["terminalId"] = "01a2d07a-3680-7000-8000-000000000e12", ["installedAt"] = "2027-01-01T09:05:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("DriverOnboarded") { Values = new Dictionary<string, string> { ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["onboardedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Driver" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftEnded") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["endedAt"] = "2027-01-04T18:00:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/shifts", "StartShift", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["terminalId"] = "01a2d07a-3680-7000-8000-000000000e12", ["zone"] = "Harbour", ["sentAt"] = "2027-01-04T06:00:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("StartShift/refuses a time too far ahead", new SpecificationBody
            {
                Note = "Fleet's clock says 6:00 AM",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("TerminalInstalled") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["terminalId"] = "01a2d07a-3680-7000-8000-000000000e12", ["installedAt"] = "2027-01-01T09:05:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("DriverOnboarded") { Values = new Dictionary<string, string> { ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["onboardedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Driver" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/shifts", "StartShift", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["terminalId"] = "01a2d07a-3680-7000-8000-000000000e12", ["zone"] = "Harbour", ["sentAt"] = "2027-01-04T09:00:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("The sent time is more than 5 minutes ahead"),
                ],
            })
            .Describe("A driver takes a cab out.");

        // From chapter 'Enter a zone', actor ''.
        // The cab says which zone it has driven into.
        model.Command<EnterZone>()
            .Emits<ZoneEntered>()
            .OnStream<Cab>()
            .LinksToSpecification("EnterZone/records a new zone", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/shifts/{shiftId}/zones", "EnterZone", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["zone"] = "Old Town", ["sentAt"] = "2027-01-04T06:20:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("ZoneEntered", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["zone"] = "Old Town", ["enteredAt"] = "2027-01-04T06:20:00Z" }) with { Stream = "Cab" },
                ],
            })
            .LinksToSpecification("EnterZone/ignores an older position", new SpecificationBody
            {
                Note = "The cab handles it and records nothing, and it is no refusal",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ZoneEntered") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["zone"] = "Harbour", ["enteredAt"] = "2027-01-04T06:30:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/shifts/{shiftId}/zones", "EnterZone", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["zone"] = "Old Town", ["sentAt"] = "2027-01-04T06:20:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("EnterZone/does nothing the second time", new SpecificationBody
            {
                Note = "The cab handles it and records nothing, and it is no refusal",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ZoneEntered") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["zone"] = "Old Town", ["enteredAt"] = "2027-01-04T06:20:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/shifts/{shiftId}/zones", "EnterZone", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["zone"] = "Old Town", ["sentAt"] = "2027-01-04T06:20:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("EnterZone/ignores a position after the shift", new SpecificationBody
            {
                Note = "The cab handles it and records nothing, and it is no refusal",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftEnded") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["endedAt"] = "2027-01-04T18:00:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/shifts/{shiftId}/zones", "EnterZone", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["zone"] = "Station", ["sentAt"] = "2027-01-04T18:05:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("EnterZone/ignores a position from an earlier shift", new SpecificationBody
            {
                Note = "The cab handles it and records nothing, and it is no refusal",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftEnded") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["endedAt"] = "2027-01-04T18:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2e46e-db00-7000-8000-000000000002", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-05T06:00:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/shifts/{shiftId}/zones", "EnterZone", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["zone"] = "Station", ["sentAt"] = "2027-01-05T06:10:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("EnterZone/refuses a cab fleet does not know", new SpecificationBody
            {
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/shifts/{shiftId}/zones", "EnterZone", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c99", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["zone"] = "Station", ["sentAt"] = "2027-01-04T06:20:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c99", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("There is no such cab"),
                ],
            })
            .LinksToSpecification("EnterZone/refuses a zone fleet does not know", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/shifts/{shiftId}/zones", "EnterZone", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["zone"] = "Moon", ["sentAt"] = "2027-01-04T06:20:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("There is no zone called Moon"),
                ],
            })
            .LinksToSpecification("EnterZone/refuses a shift the cab never had", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/shifts/{shiftId}/zones", "EnterZone", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2e46e-db00-7000-8000-000000000002", ["zone"] = "Station", ["sentAt"] = "2027-01-04T06:20:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2e46e-db00-7000-8000-000000000002" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("Cab 12 has no such shift"),
                ],
            })
            .LinksToSpecification("EnterZone/refuses a time too far ahead", new SpecificationBody
            {
                Note = "Fleet's clock says 6:20 AM",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/shifts/{shiftId}/zones", "EnterZone", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["zone"] = "Old Town", ["sentAt"] = "2027-01-04T09:20:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("The sent time is more than 5 minutes ahead"),
                ],
            })
            .Describe("The cab says which zone it has driven into.");

        // From chapter 'See the cabs on shift', actor ''.
        // The office sees every cab at work now, and which of them are free.
        model.View<CabOnShift>()
            .On<ShiftStarted>()
            .On<ZoneEntered>()
            .On<OfferReceived>()
            .On<OfferDeclined>()
            .On<OfferAccepted>()
            .On<RideConfirmed>()
            .On<CustomerPickedUp>()
            .On<CustomerDroppedOff>()
            .On<CabReleased>()
            .On<ShiftEnded>()
            .LinksToSpecification("CabOnShift/lists each cab on shift", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("DriverOnboarded") { Values = new Dictionary<string, string> { ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["onboardedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Driver" },
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("DriverOnboarded") { Values = new Dictionary<string, string> { ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d9", ["driverNumber"] = "9", ["onboardedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Driver" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["shiftId"] = "01a2df3f-5740-7000-8000-000000000003", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d9", ["driverNumber"] = "9", ["zone"] = "Station", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("CabOnShift", SpecificationReadModelShape.Rows, SpecificationMatchMode.Exact) with { Rows = [new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverNumber"] = "4", ["zone"] = "Harbour", ["since"] = "2027-01-04T06:00:00Z", ["status"] = "Free" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["shiftId"] = "01a2df3f-5740-7000-8000-000000000003", ["driverNumber"] = "9", ["zone"] = "Station", ["since"] = "2027-01-04T06:00:00Z", ["status"] = "Free" }] },
                ],
            })
            .LinksToSpecification("CabOnShift/shows the newest zone", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("DriverOnboarded") { Values = new Dictionary<string, string> { ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["onboardedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Driver" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ZoneEntered") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["zone"] = "Old Town", ["enteredAt"] = "2027-01-04T06:20:00Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("CabOnShift", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverNumber"] = "4", ["zone"] = "Old Town", ["since"] = "2027-01-04T06:00:00Z", ["status"] = "Free" }),
                ],
            })
            .LinksToSpecification("CabOnShift/leaves out a cab whose shift ended", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("DriverOnboarded") { Values = new Dictionary<string, string> { ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["onboardedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Driver" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftEnded") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["endedAt"] = "2027-01-04T18:00:00Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("CabOnShift", SpecificationReadModelShape.None, SpecificationMatchMode.Exact),
                ],
            })
            .LinksToSpecification("CabOnShift/leaves out a cab released after its shift", new SpecificationBody
            {
                Note = "The shift ended while an offer was open, and then the customer cancelled",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("DriverOnboarded") { Values = new Dictionary<string, string> { ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["onboardedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Driver" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T18:00:20Z", ["offeredAt"] = "2027-01-04T17:59:50Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftEnded") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["endedAt"] = "2027-01-04T18:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CabReleased") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["releasedAt"] = "2027-01-04T18:00:10Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("CabOnShift", SpecificationReadModelShape.None, SpecificationMatchMode.Exact),
                ],
            })
            .LinksToSpecification("CabOnShift/shows an open offer", new SpecificationBody
            {
                Note = "The clock says 08:00:05. The cab has no ride yet, so there is no ride id",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("DriverOnboarded") { Values = new Dictionary<string, string> { ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["onboardedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Driver" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("CabOnShift", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverNumber"] = "4", ["zone"] = "Harbour", ["since"] = "2027-01-04T06:00:00Z", ["status"] = "Offer", ["holdsUntil"] = "2027-01-04T08:00:30Z" }),
                ],
            })
            .LinksToSpecification("CabOnShift/shows an offer no more once its time is over", new SpecificationBody
            {
                Note = "The clock says 08:00:31. An offer that nobody answers leaves no event",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("DriverOnboarded") { Values = new Dictionary<string, string> { ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["onboardedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Driver" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("CabOnShift", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverNumber"] = "4", ["zone"] = "Harbour", ["since"] = "2027-01-04T06:00:00Z", ["status"] = "Free" }),
                ],
            })
            .LinksToSpecification("CabOnShift/shows a cab as free again after a no", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("DriverOnboarded") { Values = new Dictionary<string, string> { ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["onboardedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Driver" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferDeclined") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["declinedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("CabOnShift", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverNumber"] = "4", ["zone"] = "Harbour", ["since"] = "2027-01-04T06:00:00Z", ["status"] = "Free" }),
                ],
            })
            .LinksToSpecification("CabOnShift/shows a cab as waiting after a yes", new SpecificationBody
            {
                Note = "Dispatch has not decided yet, and the cab's own terminal says the same",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("DriverOnboarded") { Values = new Dictionary<string, string> { ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["onboardedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Driver" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("CabOnShift", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverNumber"] = "4", ["zone"] = "Harbour", ["since"] = "2027-01-04T06:00:00Z", ["status"] = "Waiting", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
                ],
            })
            .LinksToSpecification("CabOnShift/shows a cab with a ride", new SpecificationBody
            {
                Note = "The office takes the ride id from here, to cancel the ride or to record its drop-off",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("DriverOnboarded") { Values = new Dictionary<string, string> { ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["onboardedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Driver" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("CabOnShift", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverNumber"] = "4", ["zone"] = "Harbour", ["since"] = "2027-01-04T06:00:00Z", ["status"] = "On the way", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
                ],
            })
            .LinksToSpecification("CabOnShift/shows a customer on board", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("DriverOnboarded") { Values = new Dictionary<string, string> { ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["onboardedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Driver" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CustomerPickedUp") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["pickedUpAt"] = "2027-01-04T08:10:00Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("CabOnShift", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverNumber"] = "4", ["zone"] = "Harbour", ["since"] = "2027-01-04T06:00:00Z", ["status"] = "On board", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
                ],
            })
            .LinksToSpecification("CabOnShift/shows a cab as free again after the drop off", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("DriverOnboarded") { Values = new Dictionary<string, string> { ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["onboardedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Driver" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CustomerPickedUp") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["pickedUpAt"] = "2027-01-04T08:10:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CustomerDroppedOff") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["droppedOffAt"] = "2027-01-04T08:25:00Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("CabOnShift", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverNumber"] = "4", ["zone"] = "Harbour", ["since"] = "2027-01-04T06:00:00Z", ["status"] = "Free" }),
                ],
            })
            .LinksToSpecification("CabOnShift/shows a cab as free again when it lost its ride", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("DriverOnboarded") { Values = new Dictionary<string, string> { ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["onboardedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Driver" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CabReleased") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["releasedAt"] = "2027-01-04T08:04:00Z" }, Stream = "Cab" },
                ],
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.ReadModel("CabOnShift", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverNumber"] = "4", ["zone"] = "Harbour", ["since"] = "2027-01-04T06:00:00Z", ["status"] = "Free" }),
                ],
            })
            .Describe("The office sees every cab at work now, and which of them are free.");

        // From chapter 'End a shift', actor ''.
        // The driver brings the cab back.
        model.Command<EndShift>()
            .Emits<ShiftEnded>()
            .OnStream<Cab>()
            .LinksToSpecification("EndShift/ends the shift", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/shifts/{shiftId}/end", "EndShift", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["sentAt"] = "2027-01-04T18:00:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("ShiftEnded", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["endedAt"] = "2027-01-04T18:00:00Z" }) with { Stream = "Cab" },
                ],
            })
            .LinksToSpecification("EndShift/lets the office end a shift", new SpecificationBody
            {
                Note = "The office takes the shift id from the board",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/shifts/{shiftId}/end", "EndShift", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["sentAt"] = "2027-01-04T18:00:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("ShiftEnded", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["endedAt"] = "2027-01-04T18:00:00Z" }) with { Stream = "Cab" },
                ],
            })
            .LinksToSpecification("EndShift/ends a shift whose last position has a later time", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ZoneEntered") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["zone"] = "Station", ["enteredAt"] = "2027-01-04T18:03:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/shifts/{shiftId}/end", "EndShift", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["sentAt"] = "2027-01-04T18:00:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("ShiftEnded", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["endedAt"] = "2027-01-04T18:00:00Z" }) with { Stream = "Cab" },
                ],
            })
            .LinksToSpecification("EndShift/takes an end whose time is too far ahead", new SpecificationBody
            {
                Note = "The clock says 15:00. A wrong clock can't keep a shift open",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/shifts/{shiftId}/end", "EndShift", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["sentAt"] = "2027-01-04T18:00:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("ShiftEnded", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["endedAt"] = "2027-01-04T18:00:00Z" }) with { Stream = "Cab" },
                ],
            })
            .LinksToSpecification("EndShift/refuses a shift the cab never had", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/shifts/{shiftId}/end", "EndShift", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2e46e-db00-7000-8000-000000000002", ["sentAt"] = "2027-01-04T18:00:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2e46e-db00-7000-8000-000000000002" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("Cab 12 has no such shift"),
                ],
            })
            .LinksToSpecification("EndShift/does nothing the second time", new SpecificationBody
            {
                Note = "The cab handles it and records nothing, and it is no refusal",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftEnded") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["endedAt"] = "2027-01-04T18:00:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/shifts/{shiftId}/end", "EndShift", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["sentAt"] = "2027-01-04T18:00:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("EndShift/leaves the next shift alone", new SpecificationBody
            {
                Note = "The cab handles it and records nothing, and shift 2 goes on",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftEnded") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["endedAt"] = "2027-01-04T18:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2e46e-db00-7000-8000-000000000002", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-05T06:00:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/shifts/{shiftId}/end", "EndShift", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["sentAt"] = "2027-01-04T18:00:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("EndShift/refuses a cab fleet does not know", new SpecificationBody
            {
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/shifts/{shiftId}/end", "EndShift", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c99", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["sentAt"] = "2027-01-04T18:00:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c99", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("There is no such cab"),
                ],
            })
            .LinksToSpecification("EndShift/refuses an end while the cab has a ride", new SpecificationBody
            {
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T17:59:30Z", ["offeredAt"] = "2027-01-04T17:59:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T17:59:10Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/shifts/{shiftId}/end", "EndShift", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["sentAt"] = "2027-01-04T18:00:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.Refusal("Cab 12 has a ride"),
                ],
            })
            .LinksToSpecification("EndShift/ends the shift once the ride is over", new SpecificationBody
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
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/shifts/{shiftId}/end", "EndShift", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["sentAt"] = "2027-01-04T18:00:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("ShiftEnded", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["endedAt"] = "2027-01-04T18:00:00Z" }) with { Stream = "Cab" },
                ],
            })
            .LinksToSpecification("EndShift/ends the shift after the cab lost its ride", new SpecificationBody
            {
                Note = "The customer cancelled",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("CabReleased") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["releasedAt"] = "2027-01-04T08:04:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/shifts/{shiftId}/end", "EndShift", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["sentAt"] = "2027-01-04T18:00:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("ShiftEnded", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["endedAt"] = "2027-01-04T18:00:00Z" }) with { Stream = "Cab" },
                ],
            })
            .LinksToSpecification("EndShift/ends the shift while an offer is open", new SpecificationBody
            {
                Note = "The clock says 18:00:00. Dispatch is told, and looks for the next cab at once",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T18:00:20Z", ["offeredAt"] = "2027-01-04T17:59:50Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/shifts/{shiftId}/end", "EndShift", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["sentAt"] = "2027-01-04T18:00:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("ShiftEnded", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["endedAt"] = "2027-01-04T18:00:00Z" }) with { Stream = "Cab" },
                ],
            })
            .LinksToSpecification("EndShift/tells dispatch nothing of an offer whose time is over", new SpecificationBody
            {
                Note = "The clock says 18:00:00. The offer lapses in Dispatch, or has already",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T17:59:55Z", ["offeredAt"] = "2027-01-04T17:59:25Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/shifts/{shiftId}/end", "EndShift", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["sentAt"] = "2027-01-04T18:00:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("ShiftEnded", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["endedAt"] = "2027-01-04T18:00:00Z" }) with { Stream = "Cab" },
                ],
            })
            .LinksToSpecification("EndShift/goes by fleet s clock whether an offer is open", new SpecificationBody
            {
                Note = "The clock says 18:00:00, and the terminal's is 25 seconds ahead. Dispatch is told, and looks for the next cab at once",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T18:00:20Z", ["offeredAt"] = "2027-01-04T17:59:50Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/shifts/{shiftId}/end", "EndShift", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["sentAt"] = "2027-01-04T18:00:25Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.EventEmitted("ShiftEnded", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["endedAt"] = "2027-01-04T18:00:25Z" }) with { Stream = "Cab" },
                ],
            })
            .LinksToSpecification("EndShift/leaves the next shift s offer alone", new SpecificationBody
            {
                Note = "The clock says 06:01:05. The cab handles it and records nothing, and Dispatch is told nothing",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftEnded") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["endedAt"] = "2027-01-04T18:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000002", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-05T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-05T06:01:30Z", ["offeredAt"] = "2027-01-05T06:01:00Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/shifts/{shiftId}/end", "EndShift", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["sentAt"] = "2027-01-04T18:00:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .LinksToSpecification("EndShift/ignores an end that got past the check", new SpecificationBody
            {
                Note = "The driver accepted a ride after the check. The message reaches the cab itself. The cab handles it and records nothing, and it is no refusal",
                GivenEvents =
                [
                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T17:59:30Z", ["offeredAt"] = "2027-01-04T17:59:00Z" }, Stream = "Cab" },
                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T17:59:10Z" }, Stream = "Cab" },
                ],
                Act = SpecificationActDescriptor.MessageReceived("EndShift", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["sentAt"] = "2027-01-04T18:00:00Z" }),
                Outcomes =
                [
                    SpecificationOutcomeDescriptor.NothingEmitted(),
                ],
            })
            .Describe("The driver brings the cab back.");

        // The fields the board declares, so the model carries them before the code does (jasperfx#1299).
        // Once a type has members, what the code says wins; a field declared here that the code lacks is a hotspot.
        model.Shape<Cab>()
            .Field("Id").OfType<Guid>().Identity();

        model.Shape<Driver>()
            .Field("Id").OfType<Guid>().Identity();

        model.Shape<CommissionCab>()
            .Field("CabNumber").OfType<int>()
            .Field("SentAt").OfType<DateTimeOffset>();

        model.Shape<OnboardDriver>()
            .Field("DriverNumber").OfType<int>()
            .Field("SentAt").OfType<DateTimeOffset>();

        model.Shape<InstallTerminal>()
            .Field("CabId").OfType<Guid>().Identity()
            .Field("TerminalId").OfType<Guid>()
            .Field("SentAt").OfType<DateTimeOffset>();

        model.Shape<StartShift>()
            .Field("CabId").OfType<Guid>().Identity()
            .Field("ShiftId").OfType<Guid>()
            .Field("DriverId").OfType<Guid>()
            .Field("TerminalId").OfType<Guid>()
            .Field("Zone").OfType<string>()
            .Field("SentAt").OfType<DateTimeOffset>();

        model.Shape<EnterZone>()
            .Field("CabId").OfType<Guid>().Identity()
            .Field("ShiftId").OfType<Guid>()
            .Field("Zone").OfType<string>()
            .Field("SentAt").OfType<DateTimeOffset>();

        model.Shape<EndShift>()
            .Field("CabId").OfType<Guid>().Identity()
            .Field("ShiftId").OfType<Guid>()
            .Field("SentAt").OfType<DateTimeOffset>();

        model.Shape<CabCommissioned>()
            .Field("CabId").OfType<Guid>().Identity()
            .Field("CabNumber").OfType<int>()
            .Field("CommissionedAt").OfType<DateTimeOffset>();

        model.Shape<DriverOnboarded>()
            .Field("DriverId").OfType<Guid>().Identity()
            .Field("DriverNumber").OfType<int>()
            .Field("OnboardedAt").OfType<DateTimeOffset>();

        model.Shape<TerminalInstalled>()
            .Field("CabId").OfType<Guid>().Identity()
            .Field("TerminalId").OfType<Guid>()
            .Field("InstalledAt").OfType<DateTimeOffset>();

        model.Shape<ShiftStarted>()
            .Field("CabId").OfType<Guid>().Identity()
            .Field("CabNumber").OfType<int>()
            .Field("ShiftId").OfType<Guid>()
            .Field("DriverId").OfType<Guid>()
            .Field("DriverNumber").OfType<int>()
            .Field("Zone").OfType<string>()
            .Field("StartedAt").OfType<DateTimeOffset>();

        model.Shape<ZoneEntered>()
            .Field("CabId").OfType<Guid>().Identity()
            .Field("ShiftId").OfType<Guid>()
            .Field("Zone").OfType<string>()
            .Field("EnteredAt").OfType<DateTimeOffset>();

        model.Shape<ShiftEnded>()
            .Field("CabId").OfType<Guid>().Identity()
            .Field("ShiftId").OfType<Guid>()
            .Field("EndedAt").OfType<DateTimeOffset>();

        model.Shape<CabOnShift>()
            .Field("CabId").OfType<Guid>().Identity()
            .Field("CabNumber").OfType<int>()
            .Field("ShiftId").OfType<Guid>()
            .Field("DriverNumber").OfType<int>()
            .Field("Zone").OfType<string>()
            .Field("Since").OfType<DateTimeOffset>()
            .Field("Status").OfType<string>()
            .Field("RideId").OfType<Guid>().Optional()
            .Field("HoldsUntil").OfType<DateTimeOffset>().Optional();
    }
}
