// Format tien te VND
function formatVND(amount) {
    return Number(amount || 0).toLocaleString('vi-VN') + ' đ';
}
