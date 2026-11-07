import Homepage from "./Homepage";
import {Route, Routes} from "react-router-dom";
import Login from "./account/login";
import NewAccount from "./account/newAccount";

function App(){
    return(
        <Routes>
            <Route path="/login" element={<Login/>}/>
            <Route path="/account" element={<NewAccount/>}/>
            <Route path="/*" element={<Homepage/>}/>
        </Routes>
    );
}

export default App;