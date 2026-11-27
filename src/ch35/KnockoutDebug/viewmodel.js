function CustomerViewModel() {
    this.firstName = ko.observable("John");
    this.lastName = ko.observable("Smith");
    this.fullName = ko.computed(() => {
        debugger;
        return this.firstName() + " " + this.lastName();
    });
}
ko.applyBindings(new CustomerViewModel());
