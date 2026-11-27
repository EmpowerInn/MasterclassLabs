async function getRooms() {
  return Promise.resolve([{ id: 101 }]);
}
async function main() {
  const rooms = await getRooms();
  console.log(rooms[0].id);
}
main().catch(console.error);
