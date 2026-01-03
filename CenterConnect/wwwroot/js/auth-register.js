$(document).ready(function () {
    const instructorFields = $('#instructorFields');
    const roleInstructor = $('#roleInstructor');
    const roleStudent = $('#roleStudent');

    function toggleInstructorFields() {
        if (roleInstructor.is(':checked')) {
            instructorFields.slideDown(300);
            // Enable instructor fields
            instructorFields.find('input, textarea').prop('disabled', false);
        } else {
            instructorFields.slideUp(300);
            // Disable AND clear instructor fields so they don't get submitted
            instructorFields.find('input, textarea').prop('disabled', true).val('');
            $('#YearsOfExperience').val(0);
        }
    }

    // Initial state
    toggleInstructorFields();

    // Listen for role changes
    $('input[name="Role"]').on('change', toggleInstructorFields);
});