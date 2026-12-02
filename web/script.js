
$(document).ready(function() {
  $.ajax({
      url: "http://localhost:5297/api/product",
      method: "GET",
      processData: false,
      contentType: false,
      data: null
  }).done((response) => 
    {
      console.log(response);

      response.forEach(fruit => {
        console.log("---" + fruit.fruit_name);
        console.log("---" + fruit.fruit_price);
        console.log("---" + fruit.fruit_img);

         const div = document.createElement('div');
          div.className = 'fruit-item';
          div.innerHTML = `<img src="${fruit.fruit_img}" alt="${fruit.fruit_name}"  width="100" height="100"> ${fruit.fruit_name} </img><b>Rs. <span class="price">${fruit.fruit_price}</span></b><button class="add_to_cart">Add to Cart</button>`;
          $("#fruit-container").append(div);
      })
    });
});

var cart_items= [];

$(document).ready(function() {
 
    $('#add-fruit-section').hide();
  $('#add-fruit').click(() =>
  {
    $('#add-fruit-section').show();
    $('#fruit-container').hide();
  });

  $('#btn-fruit-list').click(() =>
  {
    $('#add-fruit-section').hide();
    $('#fruit-container').show();
  });
 $('#add-fruit-form').submit(function(e){
  e.preventDefault();
  const name=$('#fruit-name').val();
  const price=$('#fruit-price').val();
  console.log(name+",,,"+price);

  $.ajax({
  url: "http://localhost:5297/api/product",
  method: "POST",
  processData: false,
  contentType: false,
  beforeSend(xhr) {
    xhr.setRequestHeader("Content-Type", "application/json");
  },
  data: "{\"id\":1,\"name\":\"\",\"price\":null,\"img_Url\":null}"
}).done((response) => console.log(response));
 });
      
      // const fruits = [
      //     { id: 1, name: "Apple", img: "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRpDzVKtuWW7gfwqlUfrSTVFeSV8v27B37zVz40-vNa0A&s=10", price: 120 },
      //     { id :2, name: "Banana", img: "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRpDzVKtuWW7gfwqlUfrSTVFeSV8v27B37zVz40-vNa0A&s=10", price: 130 },
      //     { id: 3, name: "Orange", img: "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRpDzVKtuWW7gfwqlUfrSTVFeSV8v27B37zVz40-vNa0A&s=10" ,price: 150},
      //     { id: 4, name: "Strawberry", img: "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRpDzVKtuWW7gfwqlUfrSTVFeSV8v27B37zVz40-vNa0A&s=10", price: 80 }
      // ];
  
    $('#disc_btn').button({  icon: "ui-icon-cart" });
    $('#disc_btn').click(() =>{ 
        var disc_val = $('#disc_coupon').val();
        console.log(`button clicked. discount coupon:${disc_val}`);
        $('#disc_coupon').val("");
        $(".price").each((indx, ele)=>{
          var txt= $(ele).text();
          console.log(`index:${indx}, ele:${txt}`);
          var disc_price = txt * (100 - disc_val)/100;
          $(ele).text(disc_price);
          $(ele).hide().fadeIn(600);
        });
      });

      // const container = document.getElementById('fruit-container');
      // $("#fruit-container").html(htmlContent);
      // fruits.forEach(fruit => {
      //     const div = document.createElement('div');
      //     div.className = 'fruit-item';
      //     div.id = fruit.id;
      //     // div.setAttribute('onclick', 'handleClick(this)');
      //     div.innerHTML = `<img src="${fruit.img}" alt="${fruit.name}"  width="100" height="100"> ${fruit.name} </img><b>Rs. <span class="price">${fruit.price}</span></b><button class="add_to_cart">Add to Cart</button>`;
      //     $("#fruit-container").append(div);
      // });
});
      // Inline click event function passed via HTML attribute
     
  // function handleClick(element) {
  //         element.classList.toggle('active');
  //     }

  $("#fruit-container").on("click", ".add_to_cart", function() {
    let fruit = $(this).parent();
    let id = fruit.attr("id");

    // $(this).parent().toggleClass("active");
    if(fruit.hasClass("active"))
    {
      fruit.removeClass("active")
      let id = $(this).parent().attr("id");
      cart_items = cart_items.filter(item => item !== id);
    }
    else
    {
      fruit.addClass("active")
      let id = $(this).parent().attr("id");
      cart_items.push(id);
    } 
    
    $("#cart-badge").text(cart_items.length);
  }); 
 