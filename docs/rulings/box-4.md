# Rulings of box 4

One entry per ruling, as in `pre-footing.md`.

## Decline an offer

Proposed in the slice's handoff, and ruled by its freeze:

- A no is a POST to `/cabs/{cabId}/offers/{offerId}/decline`, beside the yes. It gets a 202, a 404 for a cab that Fleet doesn't know, or a 409 when the offer is not open to the cab or its driver has accepted it. (Pass 1, 2026-12-27.)
- Whether a no is in time goes by Fleet's clock when the endpoint gets it, as with a yes. The cab itself looks only whether the offer is still open. (Pass 1, 2026-12-27.)
- The cab remembers the last offer that its driver said no to. That no sent again gets the same 202, and nothing is recorded or sent, also when the cab has its next offer, the time is over or the shift has ended. (Pass 1, 2026-12-27.)
- The cab tells Dispatch in the call that is there already, `TakeNo`. A new field says whether the driver said no. Without it Dispatch takes the no as Fleet's, and can ask the cab again. (Pass 1, 2026-12-27.)
- A shift that ends while an offer is open sends Dispatch a no, as Fleet's and not the driver's. So the ride goes on at once, and the cab can be asked again if it comes back. Until now nothing was sent, and the ride waited for the lapse (`docs/handoffs/box-2-pass-5.md`). (Pass 1, 2026-12-27.)
- A ride takes no answer of Fleet's that names a cab whose driver has said no to it. Such an answer can only be an old one that was held up. (Pass 1, 2026-12-27.)
- A no that gets to the cab after the offer's time is no lapse. A cab that says no to a ride in another zone keeps its place in the line then too. The same holds for a yes, as it did, and now has a spec. (Pass 1, 2026-12-27.)
- A no that gets to Dispatch after the lapse stays without effect, as modelled. The cab can be asked again for that ride. (Pass 1, 2026-12-27.)
- Thirteen specs more than were modelled, three of them in Decline an offer. The others are in six slices that are built. Chapter 1 has 62 specs with them, and chapter 2 has 181. (Pass 1, 2026-12-27.)
- Decline an offer is box 4's first session, by itself. (Pass 1, 2026-12-27.)
- Pass 1 picks its JasperFx AI skills by topic from those listed on Erik's PC, and logs them by name only. (Pass 1, 2026-12-27.)
