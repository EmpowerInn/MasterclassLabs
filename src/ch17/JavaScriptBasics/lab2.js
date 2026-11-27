const rooms = [
  { id: 101, type: 'Standard', rateCents: 12000, available: true },
  { id: 102, type: 'Suite', rateCents: 25000, available: false },
  { id: 103, type: 'Standard', rateCents: 13000, available: true }
];

const labels = rooms
  .filter(r => r.available)
  .map(r => `${r.id} (${r.type}): $${(r.rateCents / 100).toFixed(2)}`);
console.log(labels.join('\n'));

console.log(0.1 + 0.2 === 0.3, 10 + 20 === 30);
