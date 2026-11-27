class EventBus {
  #handlers = new Map();

  on(name, handler) {
    const list = this.#handlers.get(name) ?? [];
    list.push(handler);
    this.#handlers.set(name, list);
  }

  emit(name, data) {
    for (const handler of this.#handlers.get(name) ?? []) handler(data);
  }
}

const bus = new EventBus();
bus.on('booked', r => console.log(`Email sent for ${r.id}`));
bus.on('booked', r => console.log(`Inventory updated for room ${r.room}`));
bus.emit('booked', { id: 'RES-1001', room: 205 });
