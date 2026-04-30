# Shipping & Delivery
## Player-built routes connect depos and deliver items across the world.

---

## Project Plan

### Phase 0
Define what uniquely identifies a depo
Define what uniquely identifies a route (A -> B)
Define what a unit of capacity actually means in code
Define whether capacity is stored as integer units only
Define whether route pricing belongs to the origin depo, the destination depo, or the route itself
Define whether deliveries can chain across multiple hops in MVP or only direct routes
Define how delivery delay is stored and processed
Define what happens if supply changes after an order is placed but before delivery completes
Define whether purchases reserve source items immediately or only on fulfillment
Define whether multiple Teamsters can contribute to the same route pool or if contribution ownership matters

### Phase 1
Create persistent data structures for:
	depos
	route capacity
	route pricing
	pending deliveries
	historical route usage
Create helper types:
	DepoId
	RouteKey
	PendingDelivery
	RouteStats
Create save/load logic
Create safe lookup helpers for routes and depos
Decide where runtime cache ends and persistent state begins
Add logging utilities for route creation, capacity changes, order creation, and fulfillment

Goal:
be able to create routes, store capacity, and reload the server without losing anything

### Phase 2
Todo:
Detect or register valid depos in-world
Generate stable IDs for them
Build route creation logic for origin -> destination
Create utility methods:
	get all routes from a depo
	get capacity on a route
	add capacity to a route
	consume capacity from a route
Make route direction explicit everywhere
Add debug commands or admin inspection tools:
	list depos
	list routes
	inspect route capacity
	inspect pricing

Goal:
prove the system can track directional route state cleanly

### Phase 3
Todo:

Implement container item behavior for MVP container tier
Add “pack container” interaction at origin depo
Tag packed container with origin depo metadata
Add destination submission interaction
On submission:
	validate route
	validate packed state
	convert container into route capacity
	consume or return the container appropriately
Add player feedback messages for:
	successful packing
	invalid origin
	invalid destination
	successful capacity generation
Decide whether same-origin/same-destination should be blocked
Add first-pass balance numbers for capacity per container

Goal:
one player can physically create route capacity by moving a container from one depo to another

### Phase 4
Todo:

Add stored price-per-capacity on routes or depos
Decide who is allowed to set price
Build price editing UI or command path
Add total transport cost calculator for:
	direct route
	future multi-hop route
Validate edge cases:
	zero price
	negative price
	missing price
Add route price display in route inspection/debug tools

Goal:
route capacity has an actual market cost, not just a stockpile number

### Phase 5
Todo:

Given item + quantity + destination depo:
	find candidate supply sources
	find reachable paths
	compute transport cost
	compute cheapest fulfillment plan
Return a result object showing:
	item source(s)
	path(s)
	needed capacity
	total item cost
	total transport cost
	delivery delay
Handle partial fulfillment logic, even if MVP disables it
Decide whether source aggregation is in MVP or later
Add debug command:
	“quote this order”
Test against weird cases:
	item exists but no route
	route exists but no capacity
	capacity exists but too little
	multiple valid sources
	multiple equal-cost paths

Goal:
the mod can correctly answer “can this be delivered, from where, and at what cost?” without yet moving anything

### Phase 6
Todo:

Hook into depo purchase flow or clerk UI
On confirmation:
	validate quote again
	reserve or remove source items
	consume route capacity
	create pending delivery entry
	store expected arrival time
Decide exactly when money changes hands
Decide refund behavior if fulfillment later fails
Add user-facing messages:
	order accepted
	expected delivery time
	item and delivery breakdown
Add transaction logs for debugging disputes

Goal:
a player can actually place an order and the system commits to fulfilling it

### Phase 7
Todo:

Create repeatable worker that checks pending deliveries
Deliver completed orders when arrival time is reached
Decide delivery destination:
	depo inventory
	claiming UI
	output container
Handle full inventory / blocked delivery edge cases
Mark completed deliveries cleanly
Log success/failure states
Add retry/failure strategy for edge cases

Goal:
orders resolve automatically after delay, reliably

### Phase 8
Todo:

Add route display UI:
	route name
	capacity
	price
Add purchase preview UI:
	item cost
	transport cost
	arrival time
Add route quick-view tooltip on map if possible
Add limited order confirmation summary
Make failure states readable:
	no supply
	no route
	not enough capacity

Goal:
a normal player can use the mod without needing explanation from you every time

### Phase 9
Todo:

Tune capacity per container
Tune delay times
Tune route pricing defaults
Test how easy it is to saturate the network
Test whether one Teamster can overpower the whole economy
Test whether remote towns become too frictionless
Test whether early game containers feel meaningful
Decide if distance should affect generated capacity, price, delay, or none of the above
Test competitive depos in the same town

Goal:
the system creates infrastructure gameplay, not teleportation with extra steps

### Phase 10
Todo:

Add commands to inspect:
	all depos
	all routes
	route capacity
	route usage over time
	pending deliveries
Add logging summaries
Add optional route history snapshots
Add simple diagnostics for stuck deliveries
Add admin ability to cancel or complete broken deliveries manually

Goal:
make the system maintainable on a live server

### Phase 11
Todo:

Add multiple container tiers
Add multi-hop routing if not already in MVP
Add source aggregation across many depos
Add partial fulfillment
Add route analytics in UI
Add more advanced price strategies
Add teamster-specific progression/perks
Add future hooks for Common Thread monitoring systems

Goal:
move from “working feature” to “ecosystem layer”

### MVP Go, No-Go Items
Include:
	persistent depos
	directional routes
	one container type
	manual packing and submission
	stored route capacity
	direct-route pricing
	purchase quote
	order creation
	delayed delivery
	minimal route UI
	admin debug commands

Save for later:
	multi-hop routing
	analytics history
	partial fulfillment
	multiple container tiers
	advanced route optimization