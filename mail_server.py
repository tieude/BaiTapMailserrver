import os
import socket
import smtplib
import traceback
from email.message import EmailMessage
from flask import Flask, request, jsonify
from dotenv import load_dotenv

app = Flask(__name__)
BASE_DIR = os.path.dirname(os.path.abspath(__file__))
ENV_PATH = os.path.join(BASE_DIR, ".env")


def ensure_env_file(env_path: str) -> bool:
    """Tạo file .env mẫu nếu chưa tồn tại (không ghi đè file đã có)."""
    if os.path.exists(env_path):
        return False

    sample_content = (
        "SMTP_EMAIL=\n"
        "SMTP_PASSWORD=\n"
        "RECEIVER_EMAIL=\n"
    )
    with open(env_path, "w", encoding="utf-8") as f:
        f.write(sample_content)
    print(f"[INFO] Đã tạo file .env mẫu tại: {env_path}")
    return True


def clean_env_value(value: str, remove_spaces: bool = False) -> str:
    """Loại bỏ dấu nháy kép/đơn và khoảng trắng thừa ở biến môi trường."""
    cleaned = value.strip().strip('"').strip("'").strip()
    if remove_spaces:
        cleaned = cleaned.replace(" ", "")
    return cleaned


@app.route("/send-mail", methods=["POST"])
def send_mail():
    created_sample = ensure_env_file(ENV_PATH)
    if created_sample:
        err = f"Chưa có cấu hình .env. Đã tạo file mẫu tại {ENV_PATH}, vui lòng điền SMTP_EMAIL và SMTP_PASSWORD."
        print(f"[ERROR] {err}")
        return jsonify({"error": err}), 500

    load_dotenv(dotenv_path=ENV_PATH, override=True)

    smtp_email = clean_env_value(os.getenv("SMTP_EMAIL", ""))
    smtp_password = clean_env_value(os.getenv("SMTP_PASSWORD", ""), remove_spaces=True)
    default_receiver = clean_env_value(os.getenv("RECEIVER_EMAIL", ""))

    to_email = request.form.get("to_email", "").strip() or default_receiver
    subject = request.form.get("subject", "").strip()
    body = request.form.get("body", "").strip()

    if not smtp_email or not smtp_password:
        err = "Biến SMTP_EMAIL hoặc SMTP_PASSWORD trong .env đang bị trống"
        print(f"[ERROR] {err}")
        return jsonify({"error": err}), 500

    if not to_email or "@" not in to_email or "." not in to_email:
        err = f"Email người nhận không hợp lệ: '{to_email}'"
        print(f"[ERROR] {err}")
        return jsonify({"error": err}), 400

    uploaded_file = request.files.get("file")
    has_file = bool(uploaded_file and uploaded_file.filename)

    if not body and not has_file:
        err = "Vui lòng nhập nội dung email hoặc đính kèm ít nhất một file"
        print(f"[ERROR] {err}")
        return jsonify({"error": err}), 400

    try:
        if not subject:
            if has_file:
                subject = f"[WinForms] File đính kèm: {uploaded_file.filename}"
            else:
                subject = "[WinForms] Thông báo từ ứng dụng gửi Email"

        email_body = body if body else f"Ứng dụng WinForms đã gửi file đính kèm: {uploaded_file.filename}"

        msg = EmailMessage()
        msg["Subject"] = subject
        msg["From"] = smtp_email
        msg["To"] = to_email
        msg.set_content(email_body)

        attachment_info = "không có file đính kèm"
        if has_file and uploaded_file is not None:
            file_bytes = uploaded_file.read()
            msg.add_attachment(
                file_bytes,
                maintype="application",
                subtype="octet-stream",
                filename=uploaded_file.filename,
            )
            attachment_info = f"file '{uploaded_file.filename}' ({len(file_bytes)} bytes)"

        # Ép kết nối qua IPv4 để tránh lỗi treo/chặn IPv6 trên Windows, giữ nguyên hostname cho TLS
        smtp_ipv4 = socket.gethostbyname("smtp.gmail.com")
        print(f"[INFO] Đang kết nối {smtp_ipv4}:587 bằng tài khoản {smtp_email} tới {to_email} ({attachment_info})...")

        server = smtplib.SMTP(timeout=15)
        try:
            server.connect(smtp_ipv4, 587)
            server._host = "smtp.gmail.com"
            server.ehlo()
            server.starttls()
            server.ehlo()
            server.login(smtp_email, smtp_password)
            server.send_message(msg)
        finally:
            try:
                server.quit()
            except Exception:
                pass

        print(f"[INFO] Đã gửi email tới {to_email} thành công ({attachment_info})")
        return jsonify({
            "status": "ok",
            "message": f"Đã gửi email tới {to_email} thành công ({attachment_info})"
        }), 200

    except Exception as ex:
        print(f"[ERROR] {type(ex).__name__}: {ex}")
        traceback.print_exc()
        return jsonify({"error": f"{type(ex).__name__}: {ex}"}), 500


if __name__ == "__main__":
    ensure_env_file(ENV_PATH)
    print(f"[INFO] Mail server đang khởi động tại http://127.0.0.1:5000 (env: {ENV_PATH})")
    app.run(host="127.0.0.1", port=5000, debug=True)
