const regular = rate => rate;
const member = rate => rate * 0.9;
function quote(rate, strategy) {
  return strategy(rate);
}
console.log(quote(100, member));
