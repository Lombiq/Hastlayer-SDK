# Hastlayer - Sample Assembly

A project that contains Hastlayer-compatible sample algorithms that can be transformed from another project.

`PositUnaryCalculator` provides bounded raw-memory entry points for `Posit8E2`, `Posit16E2`, `Posit32E2`, and `Posit32`.
Allocate nine 32-bit cells: cell 0 holds the input encoding, and cells 1-8 receive negate, absolute value, posit-valued
sign, nearest integer (even-integer ties), ceiling, floor, next, and prior, in that order. Narrow encodings occupy the
low 8/16 bits. NaR propagates except through next/prior, which traverse representations with wraparound.
CPU tests check all 8/16-bit encodings and independent exact 32-bit boundary/seeded vectors; the Catapult VHDL
regression covers transformation. Vendor synthesis, simulation, and device execution remain deferred.
This source-only sample is excluded from the NuGet test solution until its APIs exist in the published package.

`PositAdditionCalculator` provides bounded raw-memory entry points for `Posit8E2`, `Posit16E2`, `Posit32E2`, and
`Posit32`. Allocate eight 32-bit cells: cells 0-2 hold the encodings a, b, and c, and cells 3-7 receive a + b, a - b,
(a + b) - c, a + (b - c), and (a - c) + b, rounding once after every operator in source order. Narrow encodings occupy
the low 8/16 bits. CPU tests check all 65,536 posit8 pairs and hard/seeded 16/32-bit pairs and triples against an
independent exact-sum oracle, including triples whose explicitly fused sum differs; the Catapult VHDL regression covers
transformation. Vendor synthesis, simulation, and device execution remain deferred.
This source-only sample is excluded from the NuGet test solution until its APIs exist in the published package.

`PositMultiplicationCalculator` provides bounded raw-memory entry points for `Posit8E2`, `Posit16E2`, `Posit32E2`, and
`Posit32`. Allocate three 32-bit cells: cells 0 and 1 hold the operand encodings, and cell 2 receives their product,
rounded once from the exact value as the Posit Standard (2022) defines in sections 4.1 and 5.4. Narrow encodings
occupy the low 8/16 bits. NaR is decided before zero, so zero times NaR is NaR. CPU tests check all 65,536 posit8
pairs and independent exact hard/seeded 16/32-bit vectors; the Catapult VHDL regression covers transformation. Vendor
synthesis, simulation, and device execution remain deferred.
This source-only sample is excluded from the NuGet test solution until its APIs exist in the published package.

`PositDivisionCalculator` provides bounded raw-memory entry points for `Posit8E2`, `Posit16E2`, `Posit32E2`, and
`Posit32` division. Allocate three 32-bit cells: cells 0 and 1 hold the dividend and divisor encodings, and cell 2
receives the correctly rounded quotient. Narrow encodings occupy the low 8/16 bits. NaR operands and division by zero
give NaR. CPU tests check all posit8 pairs and independent exact 16/32-bit boundary, power-of-two, near-rounding-boundary
and seeded pairs; the Catapult VHDL regression covers transformation. Vendor synthesis, simulation, and device execution
remain deferred. This source-only sample is excluded from the NuGet test solution like `PositUnaryCalculator`.

`PositIntegerConversionCalculator` uses 21 cells for each of `Posit8E2`, `Posit16E2`, `Posit32E2` and `Posit32`.
Cells 0-1 hold raw integer bits, and cell 2 an independent posit encoding. Cells 3-10 return posit encodings for
the low 8, 16, 32 and 64 input bits, signed then unsigned per width. Cells 11-20 return integer encodings in the
same order. Narrow results are zero-extended; 64-bit values use two cells, low word first. MSB-only integer inputs
mean NaR. Integer outputs use nearest-even before range checks. Independent CPU checks and Catapult VHDL approval
cover both directions; synthesis, simulation and device checks are deferred.

`PositSqrtCalculator` uses two 32-bit cells: cell 0 holds a raw `Posit8E2`, `Posit16E2`, `Posit32E2`, or `Posit32`
encoding and cell 1 receives its square root (NaR for NaR or negative inputs). Narrow encodings occupy the low bits.
CPU tests compare every 8/16-bit input and 32-bit square, boundary and seeded vectors with independently squared
rounding thresholds. Catapult VHDL covers transformation; vendor synthesis, simulation and device checks remain
deferred. This source-only sample is excluded from the NuGet test solution.

`PositExp2Calculator` reads a raw `Posit8E2`, `Posit16E2`, `Posit32E2` or `Posit32` from cell 0 and writes the
correctly rounded binary exponential to cell 1. Allocate two cells; narrow encodings occupy the low bits. CPU
entry-point tests check all 8/16-bit inputs and 32-bit exact powers, boundary, hard and seeded inputs against
independent dyadic bounds. Catapult VHDL approval checks transformation; synthesis, simulation and device execution
remain deferred. This sample is source-only until the published package includes `Exp2`.

`PositExp2Minus1Calculator` uses the same two-cell layout for 2 raised to the input minus one, rounded only
after subtraction. CPU checks include tiny inputs and all hard cases from the rounding certificate. This source-only
sample has a separate Catapult VHDL approval; synthesis, simulation and device execution remain deferred.

`PositExpCalculator` uses the same two cells for the natural exponential, rounded once. CPU checks compare
all four entry points with direct Taylor enclosures, including all 48 hard cases. This source-only sample has
a separate Catapult VHDL approval; synthesis, simulation and device execution remain deferred.

`PositExp10Calculator` uses the same two cells for 10 raised to the input, rounded once. CPU checks compare
all four entry points against independent integer powers and root enclosures. The sample is source-only;
Catapult VHDL approval covers transformation, not synthesis, simulation or device execution.
