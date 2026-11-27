const rates = [12000, 15000, 12000];
const total = rates.reduce((sum, rate) => sum + rate, 0);
console.log(total / 100);
