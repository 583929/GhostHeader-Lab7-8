using System;
using System.Collections.Generic;

// Các lớp dữ liệu đọc / ghi bằng JsonUtility (ASM 2 – Mục 22.1). Luật của JsonUtility:
//   1. Mỗi lớp gắn [Serializable].
//   2. Dùng FIELD public, không dùng property { get; set; } – JsonUtility chỉ đọc / ghi field.
//   3. Tên field trùng đúng khóa JSON kể cả hoa thường (ASP.NET trả camelCase: accountCode, không phải AccountCode).
//      Không dùng kiểu cho phép rỗng như int? – Unity serializer không hỗ trợ.
//   4. JsonUtility không đọc được JSON có gốc là mảng → bọc thành {"items": [...]} rồi đọc qua ClassList / CharacterList.
//   5. Khóa JSON không có field tương ứng bị bỏ qua; field không có trong JSON giữ giá trị mặc định.

[Serializable]
public class LoginRequest
{
    public string username;
    public string password;
}

[Serializable]
public class LoginResponse
{
    public string token;
    public string username;
    public string role;
}

[Serializable]
public class AccountDto
{
    public int id;
    public string username;
    public string role;
    public string accountCode;
    public int balance;
}

[Serializable]
public class ClassDto
{
    public int id;
    public string name;
    public int baseHp;
    public int baseAttack;
    public int baseDefense;
    public int hpPerLevel;
    public int attackPerLevel;
    public int defensePerLevel;
}

[Serializable]
public class CharacterDto
{
    public int id;
    public string name;
    public int classId;
    public string className;
    public int level;
    public int hp;
    public int attack;
    public int defense;
    public int accountId;
}

[Serializable]
public class CreateCharacterRequest
{
    public string name;
    public int classId;
}

[Serializable]
public class ErrorDto
{
    public string message;
}

[Serializable]
public class ClassList
{
    public List<ClassDto> items;
}

[Serializable]
public class CharacterList
{
    public List<CharacterDto> items;
}
