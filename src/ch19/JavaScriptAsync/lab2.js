const delay = (ms, value) =>
  new Promise(resolve => setTimeout(() => resolve(value), ms));

async function availableHotels() {
  const results = await Promise.all([
    delay(30, { hotel: 'Downtown', rooms: 4 }),
    delay(10, { hotel: 'Airport', rooms: 0 })
  ]);
  return results.filter(r => r.rooms > 0).map(r => r.hotel);
}

console.log('start');
availableHotels().then(h => console.log('available:', h.join(', ')));
console.log('end');
