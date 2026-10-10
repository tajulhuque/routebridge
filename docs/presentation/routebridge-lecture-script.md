# RouteBridge: our example application

Ten slides introducing the business domain for a practical AI software engineering course. The live demo may extend the running time.

## Slide 1: A real application for AI software engineering

The examples in this course need a business behind them. We are going to use RouteBridge, a compact transportation management application for a freight brokerage. The aim is to give our engineering work meaningful context: people have responsibilities, words have precise meanings, and actions have consequences. We will first understand the business and then use the application as a recurring example for AI software engineering. This lecture introduces the domain; it is not yet a tour of agent tools.

## Slide 2: Why we need a realistic application

A realistic application gives us more than a collection of forms. It gives an agent a domain vocabulary to learn from documentation, code, tests, and our explanations. In freight brokerage, offering a load is not the same as having a carrier accept it. A customer charge is not carrier pay. Those distinctions must survive a change through the database, application logic, API, and interface. The project has enough interacting rules to make investigation, planning, testing, and review useful, while remaining small enough to teach. We can evaluate whether the agent understood a business requirement, rather than only whether it produced code that compiles.

## Slide 3: Meet the freight-brokerage domain

Danone sells yogurt products. KLLM is a real temperature-controlled truckload carrier. Kroger operates distribution facilities with delivery scheduling requirements. Imagine a refrigerated shipment between a product supplier and a grocery distribution center using a carrier of that kind. This is a teaching scenario, not a documented transaction or a claim about contracts among these companies. A freight broker arranges transportation between the party needing the movement and a carrier able to provide it. The carrier supplies the truck and driver. The receiver is also called the consignee. Keep the paying customer distinct from the pickup and receiving facilities: they do not have to be the same organization. The broker coordinates the work rather than owning the truck.

## Slide 4: The system tells and governs the shipment story

The X in the introduction is transportation management system, commonly shortened to TMS. RouteBridge is specifically a brokerage TMS. Its organizing record is the shipment, or load. The customer request, carrier response, stop events, documents, and financial amounts explain what was requested, what was agreed, what happened, and what supports the outcome. Participants contribute facts through the brokerage’s operations; the current product does not provide external self-service portals for all of them. The system helps guide the process and makes missing work visible. Server-side rules are authoritative. A sensible button in the browser alone cannot protect the business from stale requests or concurrent activity. Trust here means an explainable record, not a guarantee that every physical fact has been independently verified.

## Slide 5: An illustrative refrigerated delivery journey

Picture pallets of chilled yogurt leaving a supplier’s warehouse for a grocery distribution center. The broker captures the account, refrigerated equipment, pickup and delivery plan, and separately negotiated customer and carrier amounts. For illustration, the customer will pay two thousand dollars and the carrier will receive sixteen hundred dollars. The coordinator prepares the plan, and the carrier desk sends an offer to an eligible carrier. Acceptance creates an assignment. Later execution records distinguish arriving, completing pickup, starting transit, and delivery. Receiving evidence and proof of delivery support the final billing workflow. The normal journey is useful, but the difficult cases are what make this a substantial business domain. Today’s finished screens cover planning and assignment; later execution and billing are represented by domain rules, with their complete interfaces still planned.

## Slide 6: Rules are checked at different moments

Some checks are business rules, some come from a customer agreement, and some arise from regulation. They should not all be called legal compliance. RouteBridge currently checks carrier activation, insurance date, and equipment compatibility when tendering. Broader brokerage practice includes using authorized motor carriers. For covered food transportation, sanitation and adequate temperature control matter, with responsibilities divided among shippers, loaders, carriers, and receivers. Loading checks can include appropriate trailer preparation and pre-cooling. Receiving involves evaluating temperature-control conditions as appropriate. The product does not yet implement those broader checks. Before invoicing, its domain requires delivery and proof of delivery. A useful engineering question is where each rule belongs, when it must be evaluated, and what evidence supports it. These summaries are teaching context, not a complete regulatory checklist.

## Slide 7: A temperature exception becomes a workflow

Suppose a receiving team obtains a temperature reading outside the shipment specification. An air reading, a product reading, and a refrigeration setpoint are different evidence, so the system should record the measurement method rather than treating every number as interchangeable. An out-of-spec result can involve quality or safety; it is not automatically proof that the whole load is unsafe. Where a covered participant becomes aware of a possible material temperature-control failure that may render food unsafe, the food must not be distributed until the required qualified safety determination is made. The illustrative software workflow would record a hold, responsible contacts, evidence, an assessment, and an authorized disposition. A decision could lead to acceptance, partial acceptance, rejection, return, or another approved action depending on the facts and policies. RouteBridge has no temperature-exception workflow today. This is a candidate extension to teach state modeling, ownership, audit history, and tests. It would track decisions, not make food-safety judgments itself.

## Slide 8: Receiver-specific workflows share common safeguards

Different receivers can have different standard operating procedures. These two examples are fictional, not claims about Kroger or another company’s internal policy. One may require quality-manager approval and a temperature record. Another may require photographs and supplier escalation as well. A future design could let receiving organizations configure the relevant workflow while keeping common safeguards authoritative. The policy applied to an incident should be identifiable and versioned, so later changes do not rewrite the explanation for an old decision. Questions for an agent include who owns the policy, whether requirements belong to the customer account or receiving facility, what happens when evidence is missing, and whether an approval can be bypassed. RouteBridge does not currently have a configurable workflow engine. This is a concrete future exercise, not a request to add that infrastructure during this lecture.

## Slide 9: Demo the implemented planning and assignment journey

This slide supports a live demo. Start in the dashboard and shipment list. Create a shipment with equipment, commercial amounts, and an ordered pickup and delivery. Show the distinction between draft planning and ready for assignment. Search for the shipment and open the carrier desk. Compare carrier candidates, including a blocked carrier whose reason is visible. Tender to an eligible carrier, reject or cancel that attempt, and tender to another eligible carrier. Accept it and review the resulting assignment history. Keep the narration on the domain questions rather than every click. Ask what was merely offered, what was actually accepted, and what explains the shipment’s state. Do not demonstrate the proposed temperature or configurable receiver workflows as though they exist. The in-memory demo resets when its API restarts.

## Slide 10: Learn the business, preserve its rules

RouteBridge provides a shared reference for the rest of the course. It is small enough to investigate, but has enough real business meaning to make engineering decisions matter. Agents need to learn the difference between an offer and acceptance, an arrival and completed work, revenue and cost, and delivery and billing readiness. We can use the same application to teach context gathering, documentation, planning, vertical slices, tests, debugging, and reviewing work. The more advanced exception examples give us future requirements to reason about without pretending the software already solves them. The recurring question is whether a change preserves the story and the rules that make that story trustworthy.

## Sources and scope

- Danone yogurt portfolio: https://www.danoneawayfromhome.com/
- KLLM temperature-controlled trucking: https://www.kllm.com/
- Kroger distribution and receiving appointments: https://www.thekrogerco.com/vendor-suppliers/logistics/
- FMCSA broker and carrier definitions: https://www.fmcsa.dot.gov/faq/what-are-definitions-motor-carrier-broker-and-freight-forwarder-authorities
- FMCSA authorized-carrier context: https://www.fmcsa.dot.gov/sites/fmcsa.dot.gov/files/docs/small-entity-comp-guide-broker-operations-508.pdf
- FDA sanitary transportation rule: https://www.fda.gov/food/food-safety-modernization-act-fsma/fsma-final-rule-sanitary-transportation-human-and-animal-food
- FDA temperature-control failure context: https://www.fda.gov/media/97317/download

Real companies are role examples only. The shipment, prices, and receiver policies are illustrative. Temperature exception management, receiver-specific workflow configuration, external portals, live temperature monitoring, and authority verification are not implemented RouteBridge features. Planning and carrier assignment are the current demo scope; execution and billing are modeled later UI phases. Local sources: README.md, docs/domain/, docs/development/implementation-plan.md.
