using Firebase.Database;
using Firebase.Database.Query;

namespace SpendNote.Models


{
    public class FirebaseService
    {
        public readonly FirebaseClient firebase;

        public FirebaseService()
        {
            firebase = new FirebaseClient("https://spendnotebd-default-rtdb.firebaseio.com/");
        }

        public async Task RegisterUser(Users users)
        {
            users.Id = Guid.NewGuid().ToString();

            await firebase.Child("users").Child(users.Id).PutAsync(users);
        }

        public async Task<Users> LoginUser(string username, string password)
        {
            var allusers = await firebase.Child("users").OnceAsync<Users>();

            var user = allusers
                .Select(u => u.Object)
                .FirstOrDefault(u => u.Username == username && u.Password == password);

            return user;
        }

        public async Task UpdateUser(Users user)
        {
            await firebase
                .Child("users")
                .Child(user.Id)
                .PutAsync(user);
        }
    }
}
