import test from 'node:test';
import assert from 'node:assert/strict';

function total({ nights, rate }) { return nights * rate; }

test('three nights at 120 cost 360', () => {
  assert.equal(total({ nights: 3, rate: 120 }), 360);
});
