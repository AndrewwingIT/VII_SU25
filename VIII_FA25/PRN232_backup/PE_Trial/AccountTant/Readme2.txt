----POSTMAN----
lúc Run proj thì bên dưới tiêu đề sẽ có 1 link swagger.json, copy link đó (link có dạng dưới)
https://localhost:7172/swagger/v1/swagger.json

vào postman, chọn Import -> Chọn tab Link -> Dán link vào -> Chọn Continue -> Chọn Import

trên đường link nó có cái variable {{baseUrl}}
click chuột vào nó r nhấn Variable in request
ở cửa sổ mới bật ra, nó có sẵn variable baseUrl, ta chỉ cần sửa giá trị của nó
từ "/" thành đường dẫn api của mình (vd: https://localhost:7172)

cách bật console của postman: 3 gạch -> View -> Show Postman Console

---Script lưu token jwt vào variable---
vì hiện tại code của t chỉ return về 1 chuỗi string nên xài như dưới,

nhấn vào tab Scripts -> chọn Tests (là cái Post-response)

//-------------------------------------------------------------------------------

let token = pm.response.text();
pm.collectionVariables.set("bearerToken", token);
console.log("Saved JWT:", token);

//-------------------------------------------------------------------------------

nếu nó return về 1 key thì xài như dưới
giả sử response như này
//-------------------------------------------------------------------------------

{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}

//-------------------------------------------------------------------------------

thì config script như sau

//-------------------------------------------------------------------------------

let data = pm.response.json();
pm.collectionVariables.set("bearerToken", data.token);
console.log("Saved JWT:", data.token);

//-------------------------------------------------------------------------------
còn muốn xịn:
//-------------------------------------------------------------------------------

let token;

try {
    let data = pm.response.json();

    token = data.token || data.accessToken || data.jwt || data.data?.token || data.data?.accessToken;
} 
catch (e) {
    token = pm.response.text();
}

if (token) {
    pm.collectionVariables.set("bearerToken", token);
    console.log("Saved JWT:", token);
} else {
    console.warn("Token not found");
}

//-------------------------------------------------------------------------------

|Bearer token|
khi có dc token rồi thì lúc chạy mấy cái khác nó sẽ chạy dc thôi vì Postman nó bind tự động
còn nếu có lỗi 401 Unauthorized thì kiểm tra lại xem đã bind đúng chưa
thường gặp là cài bearer token sai lúc login xong (bearerToken mà cài BearerToken thì ko đúng)

|Object Id|
tất nhiên thì vừa tạo dc object mới thì sẽ cần lấy id của object đó để xài cho mấy cái sau
bởi vì nếu tạo mới thì id nó sẽ khác, ko thể fix cứng mãi dc
nên ta sẽ lưu id vào variable giống như lưu token (để ở create POST)

---Script lưu Object Id vào variable---
//-------------------------------------------------------------------------------------

let responseData = pm.response.json();
pm.collectionVariables.set("songId", responseData.songID);
console.log("Saved ID:", responseData.songID);

//-------------------------------------------------------------------------------------

nhớ thay songID thành tên key đúng với response của mình 
create nó sẽ return về object mới tạo mà, nên hàm trên chỉ lấy đúng cái id thôi, vd response như này
{
    "songID": 10,           // lấy cái này, miễn là set đúng tên key
    "title": "New Song",
    "duration": 210
}

và giờ cái id mới đó đã dc lưu ở {{songId}} - theo cái val set ở pm.coll
giờ bay vô mấy cái hàm get by id, update, delete, ở Param -> Path variable thay Value thành {{songID}}
báo đỏ thì kệ nó, tại chưa cài value cho nó á, lúc run collection nó cũng tự cài vô th (nếu đặt đúng tên)

//-------------------------------------------------------------------------------------

chuyên mục OData:
- muốn search thì thêm [EnableQuery] lên trên hàm GetAllAsync trong controller
muốn xài thì trong Postman, tab Params thêm mấy cái này:
$filter, $select, $expand, $orderby, $top, $skip, $count
ví dụ:
Key: $filter
Value: Duration ge 180 and Duration le 200

Key: $top hoặc $skip     (pagination)
Value: 2

Key: $count     
Value: true

Key: $orderby
Value: Duration desc

Key: $select
Value: SongId, Title, Duration

//-------------------------------------------------------------------------------------

chuyên mục viết test trong Postman:
- ví dụ test status code (1 hàm là đủ r, thay số thôi)

pm.test("Status code is 401", function () {
    pm.response.to.have.status(401);
});

Unauthorized 401
Get 200
Created 201
Deleted 204

Để các test theo thứ tự là
LoginFail -> LoginSuccess -> GetAll(có OData) -> Create -> Update -> Delete
có thể thêm Get bảng phụ nếu bị rảnh

//-------------------------------------------------------------------------------------
export postman
Collection -> 3 chấm bên cạnh tên collection -> More -> Export -> Chọn version 2.1 -> Export to file

note: cái đề yêu cầu role = x thì mới được call, chứ ko phải chỉ role = x thì mới dc login

//-------------------------------------------------------------------------------------
