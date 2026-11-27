const reservation = {
  id: 'RES-1001',
  guest: { name: 'Alex', loyalty: null },
  nights: 3
};

const tier = reservation.guest.loyalty?.tier ?? 'Standard';
const copy = structuredClone(reservation);
copy.guest.name = 'Sam';
console.log(tier, reservation.guest.name, copy.guest.name);

const totalNights = (...stays) => stays.reduce((sum, n) => sum + n, 0);
console.log(totalNights(2, 3, 4));
