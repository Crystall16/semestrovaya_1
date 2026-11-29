document.querySelectorAll('form[data-validate]').forEach(function (form) {
    form.addEventListener('submit', function (event) {
        var ok = true;
        form.querySelectorAll('.field-error').forEach(function (e) { e.remove(); });

        form.querySelectorAll('[data-pattern], [data-same]').forEach(function (input) {
            var valid = true;
            if (input.dataset.pattern && (input.value !== '' || input.required)) {
                valid = new RegExp(input.dataset.pattern).test(input.value);
            }
            if (input.dataset.same) {
                valid = input.value === form.elements[input.dataset.same].value;
            }
            if (!valid) {
                ok = false;
                var span = document.createElement('span');
                span.className = 'field-error';
                span.textContent = input.dataset.error;
                input.after(span);
            }
        });
        if (!ok) event.preventDefault();
    });
});

document.querySelectorAll('textarea[data-counter]').forEach(function (area) {
    var counter = document.createElement('span');
    counter.className = 'counter';
    area.after(counter);
    function update() {
        counter.textContent = area.value.length + ' / ' + area.maxLength;
    }
    area.addEventListener('input', update);
    update();
});
