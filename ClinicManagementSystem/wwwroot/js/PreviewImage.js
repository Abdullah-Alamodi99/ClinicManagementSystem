
function validateImage(input) {
    const file = input.files[0];

    if (!file) return;

    const allowedTypes = ['image/jpeg', 'image/png', 'image/jpg'];
    const maxSizeMB = 5;
    const maxSize = maxSizeMB * 1024 * 1024;

    // Type validation
    if (!allowedTypes.includes(file.type)) {
        alert('يرجى أختيار صورة بصيغة (PNG, JPEG أو JPG)');
        input.value = '';
        return;
    }

    // Size validation
    if (file.size > maxSize) {
        alert('حجم الصورة يجب أن يكون أقل من ' + maxSizeMB + 'MB');
        input.value = '';
        return;
    }
}

function showImagePreview(event) {
    const imageFile = $("#imageName")[0];

    if (imageFile && imageFile.files && imageFile.files.length > 0) {
        const imagePreview = $("#imagePreview")[0];
        const file = event.target.files[0];

        if (file) {
            const reader = new FileReader();
            reader.onload = function (e) {
                imagePreview.src = e.target.result;
                $("#removePreviewImg").removeClass("d-none").addClass("d-flex");
            };
            reader.readAsDataURL(file);
        } else {
            toastr.error("الملف غير صالح");
        }
    }
}

function removeImage() {
    const checkedGender = $("input[name='Gender']:checked").val();

    $("#imageName").val("");
    $("#removePreviewImg").removeClass("d-flex").addClass("d-none");
    if (checkedGender === 'm') {
        $("#imagePreview").attr("src", "/images/person-placeholder/Male.webp");
    } else {
        $("#imagePreview").attr("src", "/images/person-placeholder/FeMale.webp");
    }
}
