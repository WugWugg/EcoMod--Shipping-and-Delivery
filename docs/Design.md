# Design Rules (v1.0)

## 1. Depo Identity & Scope

**How are depos identified?**
Assign custom persistent DepoId

**Are all stores valid depos?**
No → Only specific placed depo objects are valid

**Can multiple depos exist in the same town?**
Yes (compete freely)

**Can players create new depos?**
Only specific objects count as depos

**Can a depo be removed or destroyed?**
Yes. All connections and capacity tied to that depo are deleted. Upstream capacity is lost (no redistribution)

## 2. Connection Definition

**What defines a connection?**
Unordered pair of depos (DepoA ↔ DepoB). Connections are not directional at the user level.

**Connection Types:**

1. Capacity Connection
    1. Built by hauling packed crates between depos
    2. Stores capacity (integer units)
    3. Costs money to use
    4. Generates revenue when used
    5. Capacity is shared bidirectionally
2. Peering Connection
    1. Created by mutual agreement between two depo owners
    2. Requires depos to be within a defined proximity
    3. Has no capacity
    4. Costs nothing to use
    5. Cannot be used for hauling
    6. Cannot generate capacity
    7. Does not generate revenue

Peering acts as a network bridge, allowing two depos to behave as a single node for routing.

## 3. Transport Capacity

**What is capacity measured in?**
Integer units (1 = 1 stack)

**Is capacity fungible?**
Yes

- 1 unit of capacity is identical to any other unit of capacity on that connection
- It doesn’t matter *who created it*
- It doesn’t matter *when it was created*
- It doesn’t matter *how it was created*

**Is capacity stored per connection?**
Yes

**Does capacity expire?**
No

**Can capacity go negative?**
No.

**Capacity Rules:**

- Capacity exists only on capacity connections
- Capacity is consumed when used for delivery
- Capacity is shared across both directions of a connection

## 4. Pricing Model

**Where is price defined?**
Per connection

**Who sets the price?**
Depo owner. Is priced per Capacity unit.

**Can price be zero or negative?**
No

**Pricing Rules:**

- Pricing applies only to capacity connections
- Peering connections:
    - have no cost
    - cannot be priced

## 5. Routing Logic (MVP Scope)

**Multi-hop routing:**

- Yes

**Source selection:**

- Player-selected source depo (single source)

**Supply aggregation:**

- No (single source only)

**Routing Across Connection Types**

- Routing may traverse both connection types.

**Rules:**

- A valid route must include at least one capacity connection
- Peering connections:
    - do not consume capacity
    - do not add cost
    - Peering connections cannot be chained
    - Peering does not propagate
- System finds a valid path from source to destination
    - Path may include both capacity links and peering links
    - Peering links add no cost and consume no capacity
    - Capacity links add cost and consume capacity
    - All required capacities are reserved atomically at confirmation
    - If no full valid path exists, purchase is blocked

## 6. Inventory Commitment

**When are items reserved?**
At order confirmation

**Reservation behavior:**

- Items are immediately removed from source inventory
- If items disappear before delivery the order fails and is not submitted

## 7. Capacity Consumption

**When is capacity consumed?**
At order confirmation

**If delivery fails after consumption:**
Capacity is refunded

## 8. Delivery Timing

**Delivery delay:**
Fixed time (e.g. 5–10 minutes)

**Is delivery time visible?**
Yes

**Processing method:**
Periodic worker (e.g. every 60 seconds)

## 9. Delivery Destination

**Where do delivered items go?**
Into destination depo inventory

**If destination is full:**
Delivery waits

**Order contention:**
Atomic reservation (no race conditions)

## 10. Teamster Ownership & Gameplay

**Who owns capacity?**
Owned by origin depo via crate creation

**Are contributors paid automatically?**
Yes — when crate is delivered (paid by origin depo)

**Who earns when capacity is used?**
Depo owner of the connection being used

**Can multiple teamsters contribute?**
Yes

**Crate Rules:**

- Crates are tagged with origin depo only
- Crates do NOT store destination
- Crates can be traded freely
- Crates generate capacity only when delivered to another depo

**Submission Rules:**
When a crate from Depo A is delivered to Depo B:

1. Capacity is added to connection A ⇄ B
2. Payment is made by Depo A to the deliverer
3. Payment must succeed or submission fails
4. Crate is consumed

**Constraints:**

- Crates cannot be submitted to their origin depo
- Depo must have sufficient funds to pay hauler

**🚫 Peering Constraints**

- Non-Transitive Rule:
If DepoA is peered with DepoB, and DepoB is peered with DepoC
DepoA is NOT peered with DepoC
- No Peering Chains
- Multiple peering links can exist in a route, but not one after the other
- No Peering-Only Routing — A route composed only of peering connections is invalid

## 11. Failure & Edge Cases

**If no valid connection exists:**
Block purchase

**If not enough capacity:**
Block purchase

**If route exists but no supply:**
Block

## 12. MVP Scope Lock

**Included:**

- Single crate type
- Inventory slot reserving (to ensure destination inventory can physically hold the ordered items)
- No partial fulfillment
- Fixed delivery delay
- Multi-hop routing
- single-source orders + player-selected source
- automatic suggested cheapest path from that source to destination
- peering allowed in paths + peering contributes no cost/capacity

**Explicitly NOT included:**

- Contribution tracking / revenue splitting
- Advanced pricing strategies
- Peering economics and/or Contracts between players
- Capacity expiration
- multi-source aggregation (this may never be implemented and just left to the player)
- split orders
- automatic “best mix” purchasing from several suppliers

## 13. Sanity Check

**What does a Teamster do?**
A teamster crafts and transports crates between depos to expand shipping connections and get paid for delivery work.

**What does a player experience?**
A player can buy and sell goods through connected depos, paying shipping costs for expanded access to markets.

**What prevents teleportation?**
Capacity-limited connections and the requirement for physical hauling prevent unlimited or free item movement.

## Mental Model

Capacity connections = roads (built, paid, limited)
Peering connections = border crossings (permission only)
Goods move along roads. Borders only allow access.