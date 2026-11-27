const room = { id: 101, rate: 120, available: true };
const { id, rate } = room;
const booked = { ...room, available: false };
console.log(id, rate, booked.available, room.available);
