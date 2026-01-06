function setImage(personImg) {
    var imageFile = document.getElementById("imageName");
    if ((personImg === "" || personImg == null) && imageFile.files.length == 0) {
        const checkedGender = document.querySelector('.gender:checked');
        var Img = document.getElementById("imagePreview");

        if (checkedGender) {
            if (checkedGender.value === "m") {
                Img.src = "/images/person-placeholder/Male.webp";
            }
            else {
                Img.src = "/images/person-placeholder/FeMale.webp";
            }
        }
    }
}